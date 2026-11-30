using System.Data;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using PortfolioMvc.Modules.SocialPublishing.Data;
using PortfolioMvc.Modules.SocialPublishing.Models;

namespace PortfolioMvc.Modules.SocialPublishing.Services;

public sealed class PublishingJobService
{
    public static TimeZoneInfo CalendarZone => PublishingTimeZone.Vietnam;
    private readonly SocialPublishingDb _db;
    private readonly ISocialPublishingProvider _provider;

    public PublishingJobService(SocialPublishingDb db, ISocialPublishingProvider provider)
    {
        _db = db;
        _provider = provider;
    }

    public static DateTimeOffset ToUtc(DateTime local) =>
        TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(local, DateTimeKind.Unspecified), CalendarZone);

    public async Task<string?> CreateAsync(PublishingJobInput input, CancellationToken ct)
    {
        var video = await _db.PublishingVideos.AsNoTracking().SingleOrDefaultAsync(x => x.Id == input.VideoId, ct);
        if (video is null) return "Video không tồn tại.";

        PublishingPreset? preset = null;
        var ids = input.AccountIds.ToHashSet();
        if (input.PresetId is int presetId)
        {
            preset = await _db.PublishingPresets.AsNoTracking().Include(x => x.Accounts)
                .SingleOrDefaultAsync(x => x.Id == presetId, ct);
            if (preset is null) return "Preset không tồn tại.";
            ids.UnionWith(preset.Accounts.Select(x => x.AccountId));
            if (preset.GroupId is int groupId)
                ids.UnionWith(await _db.SocialAccountGroupMembers.Where(x => x.GroupId == groupId)
                    .Select(x => x.AccountId).ToListAsync(ct));
        }
        if (ids.Count is 0 or > 100) return "Chọn từ 1 đến 100 tài khoản đích.";

        var accounts = await _db.SocialAccounts.AsNoTracking().Include(x => x.Platform)
            .Where(x => ids.Contains(x.Id) && x.IsActive && x.Platform.IsActive).ToListAsync(ct);
        if (accounts.Count != ids.Count) return "Có tài khoản hoặc nền tảng đã tắt hay không còn tồn tại.";
        if (accounts.Any(x => _provider.GetPublishingPage(x.Platform.PlatformType) is null))
            return "Có nền tảng chưa hỗ trợ bàn giao thủ công.";
        if (accounts.Any(x => x.Platform.MaxFileSize is long limit && video.FileSize > limit))
            return "Kích thước video vượt giới hạn của ít nhất một nền tảng.";

        if (input.ScheduledLocal is DateTime local && local.Year is < 2000 or > 2099)
            return "Chọn năm từ 2000 đến 2099.";
        if (preset?.Timing == PublishingTiming.Scheduled && !input.ScheduledLocal.HasValue)
            return "Preset này yêu cầu ngày giờ đăng.";
        var scheduled = input.ScheduledLocal.HasValue ? ToUtc(input.ScheduledLocal.Value) : DateTimeOffset.UtcNow;
        if (!IsWithinWindow(scheduled, preset)) return "Thời gian đăng nằm ngoài khung giờ của preset.";
        var captions = preset is null
            ? new Dictionary<int, string>()
            : JsonSerializer.Deserialize<Dictionary<int, string>>(preset.CaptionOverridesJson) ?? new();
        var caption = input.Caption?.Trim();
        _db.PublishingJobs.AddRange(accounts.Select(account => new PublishingJob
        {
            VideoId = video.Id, AccountId = account.Id, PlatformId = account.PlatformId, PresetId = preset?.Id,
            Caption = !string.IsNullOrEmpty(caption) ? caption : captions.GetValueOrDefault(account.PlatformId) ?? "",
            ScheduledAt = scheduled, Status = input.RequireApproval || preset?.RequireApproval == true
                ? PublishingJobStatus.WaitingForApproval : PublishingJobStatus.Scheduled
        }));
        try
        {
            await _db.SaveChangesAsync(ct);
            return null;
        }
        catch (DbUpdateException error) when (error.InnerException is SqlException { Number: 2601 or 2627 })
        {
            return "Ít nhất một tài khoản đã có tác vụ cho video này. Không tạo thêm tác vụ trùng.";
        }
    }

    public async Task<string?> ChangeAsync(long id, string change, DateTime? local, string? url, CancellationToken ct)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        try
        {
            var job = await _db.PublishingJobs.Include(x => x.Account).ThenInclude(x => x.Platform)
                .SingleOrDefaultAsync(x => x.Id == id, ct);
            if (job is null) return "Tác vụ không tồn tại.";
            var now = DateTimeOffset.UtcNow;
            var status = job.StatusAt(now);
            var preset = job.PresetId is int presetId
                ? await _db.PublishingPresets.AsNoTracking().SingleOrDefaultAsync(x => x.Id == presetId, ct) : null;
            switch (change)
            {
                case "approve" when status == PublishingJobStatus.WaitingForApproval:
                    job.Status = PublishingJobStatus.Scheduled;
                    break;
                case "cancel" when status is not (PublishingJobStatus.Published or PublishingJobStatus.Cancelled):
                    job.Status = PublishingJobStatus.Cancelled;
                    break;
                case "reschedule" when local.HasValue && status is not (PublishingJobStatus.Published or PublishingJobStatus.Cancelled):
                    if (local.Value.Year is < 2000 or > 2099) return "Chọn năm từ 2000 đến 2099.";
                    var scheduled = ToUtc(local.Value);
                    if (!IsWithinWindow(scheduled, preset)) return "Thời gian đăng nằm ngoài khung giờ của preset.";
                    job.ScheduledAt = scheduled;
                    break;
                case "confirm" when status == PublishingJobStatus.WaitingForUser:
                    if (!job.Account.IsActive || !job.Account.Platform.IsActive) return "Tài khoản hoặc nền tảng đã tắt.";
                    url = url?.Trim();
                    if (string.IsNullOrEmpty(url) || url.Length > 1000 || !_provider.IsPostUrl(job.Account.Platform.PlatformType, url))
                        return "Nhập URL HTTPS của bài đăng trên đúng nền tảng.";
                    job.Status = PublishingJobStatus.Published;
                    job.PublishedAt = now;
                    job.Account.LastPublishedAt = now;
                    job.PostUrl = url;
                    break;
                default:
                    return "Thao tác không phù hợp với trạng thái hiện tại.";
            }

            await _db.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
            return null;
        }
        catch (Exception error) when (error is DbUpdateConcurrencyException or SqlException { Number: 1205 }
            || error is DbUpdateException { InnerException: SqlException { Number: 1205 } })
        {
            return "Tác vụ vừa thay đổi. Tải lại để kiểm tra trạng thái.";
        }
    }

    private static bool IsWithinWindow(DateTimeOffset scheduled, PublishingPreset? preset)
    {
        if (preset?.WindowStart is not TimeSpan start || preset.WindowEnd is not TimeSpan end) return true;
        var zone = PublishingTimeZone.Resolve(preset.TimeZone);
        if (zone is null) return false;
        var time = TimeZoneInfo.ConvertTime(scheduled, zone).TimeOfDay;
        return start < end ? time >= start && time < end : time >= start || time < end;
    }
}
