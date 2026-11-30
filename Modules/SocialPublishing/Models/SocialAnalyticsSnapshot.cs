using System.ComponentModel.DataAnnotations;

namespace PortfolioMvc.Modules.SocialPublishing.Models;

public sealed class SocialAnalyticsSnapshot
{
    public long Id { get; set; }
    public long JobId { get; set; }
    public PublishingJob Job { get; set; } = null!;
    public DateTimeOffset CapturedAt { get; set; }
    [StringLength(250)] public string Source { get; set; } = "";
    public long? Views { get; set; }
    public long? Likes { get; set; }
    public long? Comments { get; set; }
    public long? Shares { get; set; }
    public long? Saves { get; set; }
    public long? Clicks { get; set; }
    public long? Orders { get; set; }
}

public sealed class SocialAnalyticsInput : IValidatableObject
{
    [Range(1, long.MaxValue)] public long JobId { get; set; }
    [Required, StringLength(250)] public string Source { get; set; } = "";
    [Range(0, long.MaxValue)] public long? Views { get; set; }
    [Range(0, long.MaxValue)] public long? Likes { get; set; }
    [Range(0, long.MaxValue)] public long? Comments { get; set; }
    [Range(0, long.MaxValue)] public long? Shares { get; set; }
    [Range(0, long.MaxValue)] public long? Saves { get; set; }
    [Range(0, long.MaxValue)] public long? Clicks { get; set; }
    [Range(0, long.MaxValue)] public long? Orders { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Views is null && Likes is null && Comments is null && Shares is null && Saves is null && Clicks is null && Orders is null)
            yield return new ValidationResult("Nhập ít nhất một chỉ số.");
    }
}

public sealed record SocialAnalyticsPage(
    PublishingJob Job, IReadOnlyList<SocialAnalyticsSnapshot> Snapshots, SocialAnalyticsInput Input);
