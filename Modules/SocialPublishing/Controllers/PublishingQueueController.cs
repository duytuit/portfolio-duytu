using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioMvc.Modules.SocialPublishing.Data;
using PortfolioMvc.Modules.SocialPublishing.Models;
using PortfolioMvc.Modules.SocialPublishing.Services;
using PortfolioMvc.Modules.Users;

namespace PortfolioMvc.Modules.SocialPublishing.Controllers;

[Route(SocialPublishingModule.RoutePrefix + "/queue")]
[Authorize(Policy = SocialPublishingModule.Policy)]
[AutoValidateAntiforgeryToken]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class PublishingQueueController : Controller
{
    private readonly SocialPublishingDb _db;
    private readonly PublishingJobService _jobs;
    private readonly PublishingVideoStore _videos;

    public PublishingQueueController(SocialPublishingDb db, PublishingJobService jobs, PublishingVideoStore videos)
    {
        _db = db;
        _jobs = jobs;
        _videos = videos;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(DateTime? date, string? period, int? platformId, int? accountId,
        int? groupId, PublishingJobStatus? status, CancellationToken ct)
    {
        if (!ModelState.IsValid) return BadRequest();
        var now = DateTimeOffset.UtcNow;
        var day = DateOnly.FromDateTime(date ?? TimeZoneInfo.ConvertTime(now, PublishingJobService.CalendarZone).DateTime);
        if (day.Year is < 2000 or > 2099) return BadRequest();
        period = period is "day" or "month" ? period : "week";
        var start = period switch
        {
            "month" => new DateOnly(day.Year, day.Month, 1),
            "week" => day.AddDays(-((int)day.DayOfWeek + 6) % 7),
            _ => day
        };
        var end = period switch { "month" => start.AddMonths(1), "week" => start.AddDays(7), _ => start.AddDays(1) };
        var from = PublishingJobService.ToUtc(start.ToDateTime(TimeOnly.MinValue));
        var until = PublishingJobService.ToUtc(end.ToDateTime(TimeOnly.MinValue));
        var query = _db.PublishingJobs.AsNoTracking().Include(x => x.Video).Include(x => x.Account)
            .ThenInclude(x => x.Platform).Where(x => x.ScheduledAt >= from && x.ScheduledAt < until);
        if (platformId.HasValue) query = query.Where(x => x.PlatformId == platformId);
        if (accountId.HasValue) query = query.Where(x => x.AccountId == accountId);
        if (groupId.HasValue) query = query.Where(x => _db.SocialAccountGroupMembers.Any(member =>
            member.GroupId == groupId && member.AccountId == x.AccountId));
        query = status switch
        {
            PublishingJobStatus.WaitingForUser => query.Where(x => x.Status == PublishingJobStatus.Scheduled && x.ScheduledAt <= now),
            PublishingJobStatus.Scheduled => query.Where(x => x.Status == status && x.ScheduledAt > now),
            not null => query.Where(x => x.Status == status),
            null => query
        };

        var jobs = await query.OrderBy(x => x.ScheduledAt).ThenBy(x => x.Id).Take(200).ToListAsync(ct);
        var videos = await _db.PublishingVideos.AsNoTracking().OrderByDescending(x => x.CreatedAt).Take(200).ToListAsync(ct);
        var accounts = await _db.SocialAccounts.AsNoTracking().Include(x => x.Platform).OrderBy(x => x.AccountName).ToListAsync(ct);
        var presets = await _db.PublishingPresets.AsNoTracking().OrderBy(x => x.Name).ToListAsync(ct);
        var groups = await _db.SocialAccountGroups.AsNoTracking().OrderBy(x => x.Name).ToListAsync(ct);
        return View("~/Modules/SocialPublishing/Views/Queue.cshtml",
            new PublishingQueuePage(videos, accounts, presets, jobs, new PublishingJobInput(),
                start, end, period, platformId, accountId, groupId, groups, status));
    }

    [HttpPost("videos")]
    [RequestSizeLimit(PublishingVideoStore.MaxUploadBytes + 64 * 1024)]
    public async Task<IActionResult> Upload(IFormFile? video, string? title, CancellationToken ct)
    {
        if (video is null || string.IsNullOrWhiteSpace(title) || title.Trim().Length > 150)
            return Back("Nhập tiêu đề và chọn tệp MP4.");
        return Back(await _videos.AddAsync(video, title, ct));
    }

    [HttpGet("videos/{id:guid}")]
    public async Task<IActionResult> VideoFile(Guid id, bool download, CancellationToken ct)
    {
        var path = _videos.PathFor(id);
        if (!System.IO.File.Exists(path) || !await _db.PublishingVideos.AnyAsync(x => x.Id == id, ct))
            return NotFound();
        Response.Headers["X-Content-Type-Options"] = "nosniff";
        return PhysicalFile(path, "video/mp4", download ? $"{id:N}.mp4" : null, enableRangeProcessing: true);
    }

    [HttpPost("jobs")]
    public async Task<IActionResult> Create(PublishingJobInput input, CancellationToken ct) =>
        Back(ModelState.IsValid ? await _jobs.CreateAsync(input, ct) : "Kiểm tra dữ liệu tác vụ.", input.ScheduledLocal);

    [HttpPost("jobs/{id:long}/approve")]
    [Authorize(Policy = UsersModule.AdministratorPolicy)]
    public async Task<IActionResult> Approve(long id, DateTime? date, string? period, CancellationToken ct) =>
        Back(await _jobs.ChangeAsync(id, "approve", null, null, ct), date, period);

    [HttpPost("jobs/{id:long}/change")]
    public async Task<IActionResult> Change(long id, string change, DateTime? local, string? url,
        DateTime? date, string? period, CancellationToken ct)
    {
        if (!ModelState.IsValid || change is not ("cancel" or "reschedule" or "confirm")) return BadRequest();
        return Back(await _jobs.ChangeAsync(id, change, local, url, ct), local ?? date, period);
    }

    private IActionResult Back(string? error, DateTime? date = null, string? period = null)
    {
        if (error is not null) TempData["PublishingQueueError"] = error;
        return RedirectToAction(nameof(Index), new { date = date?.ToString("yyyy-MM-dd"), period });
    }
}
