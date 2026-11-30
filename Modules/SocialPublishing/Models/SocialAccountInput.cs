using System.ComponentModel.DataAnnotations;

namespace PortfolioMvc.Modules.SocialPublishing.Models;

public sealed class SocialAccountInput
{
    [Range(1, int.MaxValue)] public int PlatformId { get; set; }
    [Required, StringLength(100)] public string AccountName { get; set; } = "";
    [Required, StringLength(100)] public string Username { get; set; } = "";
    [StringLength(40)] public string? AccountType { get; set; }
    [StringLength(128)] public string? PageId { get; set; }
    [StringLength(128)] public string? ChannelId { get; set; }
    [Range(1, 1000)] public int DailyPostLimit { get; set; } = 1;
    [Range(1, 50)] public int MaxConcurrentJobs { get; set; } = 1;
    [Range(0, 1000)] public int Priority { get; set; }
}
