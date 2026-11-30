using System.ComponentModel.DataAnnotations;

namespace PortfolioMvc.Modules.SocialPublishing.Models;

public sealed class PublishingPreset
{
    public int Id { get; set; }
    [MaxLength(100)] public string Name { get; set; } = "";
    public int? GroupId { get; set; }
    public SocialAccountGroup? Group { get; set; }
    public List<PublishingPresetAccount> Accounts { get; set; } = new();
    public bool AutoPublish { get; set; }
    public PublishingTiming Timing { get; set; }
    public bool RequireApproval { get; set; } = true;
    public int DailyPostLimit { get; set; } = 1;
    public int MinimumIntervalMinutes { get; set; }
    public TimeSpan? WindowStart { get; set; }
    public TimeSpan? WindowEnd { get; set; }
    [MaxLength(128)] public string TimeZone { get; set; } = "Asia/Ho_Chi_Minh";
    public int RetryLimit { get; set; } = 3;
    [MaxLength(40)] public string Privacy { get; set; } = "private";
    public bool CommercialDisclosure { get; set; }
    public bool AIContentDisclosure { get; set; }
    public bool CollectAnalytics { get; set; }
    public string CaptionOverridesJson { get; set; } = "{}";
}
