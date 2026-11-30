using System.ComponentModel.DataAnnotations;

namespace PortfolioMvc.Modules.SocialPublishing.Models;

public sealed class PublishingJobInput
{
    [Required] public Guid? VideoId { get; set; }
    [MaxLength(100)] public int[] AccountIds { get; set; } = Array.Empty<int>();
    public int? PresetId { get; set; }
    [StringLength(5000)] public string? Caption { get; set; }
    public DateTime? ScheduledLocal { get; set; }
    public bool RequireApproval { get; set; }
}

public sealed record PublishingQueuePage(
    IReadOnlyList<PublishingVideo> Videos, IReadOnlyList<SocialAccount> Accounts,
    IReadOnlyList<PublishingPreset> Presets, IReadOnlyList<PublishingJob> Jobs,
    PublishingJobInput Input, DateOnly Start, DateOnly End, string Period, int? PlatformId,
    int? AccountId, int? GroupId, IReadOnlyList<SocialAccountGroup> Groups, PublishingJobStatus? Status);
