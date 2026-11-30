namespace PortfolioMvc.Modules.SocialPublishing.Models;

public sealed record SocialDashboard(
    IReadOnlyList<SocialPlatformSummary> Platforms, IReadOnlyList<SocialAccount> Accounts, SocialAccountInput Input);
