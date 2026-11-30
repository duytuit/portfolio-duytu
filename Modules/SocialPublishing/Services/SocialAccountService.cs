using Microsoft.EntityFrameworkCore;
using PortfolioMvc.Modules.SocialPublishing.Data;
using PortfolioMvc.Modules.SocialPublishing.Models;

namespace PortfolioMvc.Modules.SocialPublishing.Services;

public sealed class SocialAccountService : ISocialAccountService
{
    private readonly SocialPublishingDb _db;

    public SocialAccountService(SocialPublishingDb db) => _db = db;

    public async Task<string?> AddManualAsync(SocialAccountInput input, CancellationToken cancellationToken)
    {
        if (!await _db.SocialPlatforms.AnyAsync(
            platform => platform.Id == input.PlatformId && platform.IsActive, cancellationToken))
            return "Nền tảng đã tắt hoặc không tồn tại.";

        _db.SocialAccounts.Add(new SocialAccount
        {
            PlatformId = input.PlatformId,
            AccountName = input.AccountName.Trim(),
            Username = input.Username.Trim(),
            AccountType = input.AccountType?.Trim() ?? "",
            PageId = input.PageId?.Trim() ?? "",
            ChannelId = input.ChannelId?.Trim() ?? "",
            DailyPostLimit = input.DailyPostLimit,
            MaxConcurrentJobs = input.MaxConcurrentJobs,
            Priority = input.Priority
        });
        try
        {
            await _db.SaveChangesAsync(cancellationToken);
            return null;
        }
        catch (DbUpdateException error) when (error.InnerException is Microsoft.Data.SqlClient.SqlException
            { Number: 2601 or 2627 })
        {
            return "Tên người dùng đã có trên nền tảng này.";
        }
    }

    public async Task<bool> SetActiveAsync(int id, bool active, CancellationToken cancellationToken)
    {
        var account = await _db.SocialAccounts.FindAsync(new object[] { id }, cancellationToken);
        if (account is null) return false;
        account.IsActive = active;
        await _db.SaveChangesAsync(cancellationToken);
        return true;
    }
}
