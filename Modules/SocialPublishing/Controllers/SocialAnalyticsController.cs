using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioMvc.Modules.SocialPublishing.Data;
using PortfolioMvc.Modules.SocialPublishing.Models;

namespace PortfolioMvc.Modules.SocialPublishing.Controllers;

[Route(SocialPublishingModule.RoutePrefix + "/analytics/{jobId:long}")]
[Authorize(Policy = SocialPublishingModule.Policy)]
[AutoValidateAntiforgeryToken]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class SocialAnalyticsController : Controller
{
    private readonly SocialPublishingDb _db;

    public SocialAnalyticsController(SocialPublishingDb db) => _db = db;

    [HttpGet]
    public Task<IActionResult> Index(long jobId, CancellationToken ct) =>
        PageView(jobId, new SocialAnalyticsInput(), ct);

    [HttpPost]
    public async Task<IActionResult> Add(long jobId, SocialAnalyticsInput input, CancellationToken ct)
    {
        if (jobId != input.JobId) return BadRequest();
        if (!ModelState.IsValid) return await PageView(jobId, input, ct);
        if (!await _db.PublishingJobs.AnyAsync(x => x.Id == jobId && x.Status == PublishingJobStatus.Published, ct))
            return NotFound();

        _db.SocialAnalyticsSnapshots.Add(new SocialAnalyticsSnapshot
        {
            JobId = jobId, CapturedAt = DateTimeOffset.UtcNow, Source = input.Source.Trim(),
            Views = input.Views, Likes = input.Likes, Comments = input.Comments, Shares = input.Shares,
            Saves = input.Saves, Clicks = input.Clicks, Orders = input.Orders
        });
        await _db.SaveChangesAsync(ct);
        return RedirectToAction(nameof(Index), new { jobId });
    }

    private async Task<IActionResult> PageView(long jobId, SocialAnalyticsInput input, CancellationToken ct)
    {
        var job = await _db.PublishingJobs.AsNoTracking().Include(x => x.Video).Include(x => x.Account)
            .ThenInclude(x => x.Platform).SingleOrDefaultAsync(x => x.Id == jobId && x.Status == PublishingJobStatus.Published, ct);
        if (job is null) return NotFound();
        var snapshots = await _db.SocialAnalyticsSnapshots.AsNoTracking().Where(x => x.JobId == jobId)
            .OrderByDescending(x => x.CapturedAt).ThenByDescending(x => x.Id).Take(100).ToListAsync(ct);
        input.JobId = jobId;
        return View("~/Modules/SocialPublishing/Views/Analytics.cshtml", new SocialAnalyticsPage(job, snapshots, input));
    }
}
