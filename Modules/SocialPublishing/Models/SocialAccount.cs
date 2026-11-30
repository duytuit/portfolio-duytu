using System.ComponentModel.DataAnnotations;

namespace PortfolioMvc.Modules.SocialPublishing.Models;

public sealed class SocialAccount
{
    public int Id { get; set; }
    public int PlatformId { get; set; }
    public SocialPlatform Platform { get; set; } = null!;
    [MaxLength(100)] public string AccountName { get; set; } = "";
    [MaxLength(100)] public string Username { get; set; } = "";
    [MaxLength(128)] public string ExternalAccountId { get; set; } = "";
    [MaxLength(500)] public string ProfileImage { get; set; } = "";
    [MaxLength(40)] public string AccountType { get; set; } = "";
    [MaxLength(128)] public string PageId { get; set; } = "";
    [MaxLength(128)] public string ChannelId { get; set; } = "";
    [MaxLength(40)] public string ConnectionType { get; set; } = "Manual";
    [MaxLength(2000)] public string GrantedScopes { get; set; } = "";
    [MaxLength(128)] public string BrowserProfileId { get; set; } = "";
    public int DailyPostLimit { get; set; } = 1;
    public int MaxConcurrentJobs { get; set; } = 1;
    public int Priority { get; set; }
    public bool IsActive { get; set; } = true;
    [MaxLength(40)] public string LoginStatus { get; set; } = "Disconnected";
    public DateTimeOffset? LastPublishedAt { get; set; }
    [MaxLength(1000)] public string? LastError { get; set; }
}
