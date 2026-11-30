using System.ComponentModel.DataAnnotations;

namespace PortfolioMvc.Modules.SocialPublishing.Models;

public enum PublishingJobStatus { WaitingForApproval, Scheduled, Published, Cancelled, WaitingForUser }

public sealed class PublishingVideo
{
    public Guid Id { get; set; }
    [MaxLength(150)] public string Title { get; set; } = "";
    [MaxLength(64)] public string Sha256 { get; set; } = "";
    public long FileSize { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}

public sealed class PublishingJob
{
    public long Id { get; set; }
    public Guid VideoId { get; set; }
    public PublishingVideo Video { get; set; } = null!;
    public int AccountId { get; set; }
    public SocialAccount Account { get; set; } = null!;
    public int PlatformId { get; set; }
    public int? PresetId { get; set; }
    [MaxLength(5000)] public string Caption { get; set; } = "";
    public DateTimeOffset ScheduledAt { get; set; }
    public PublishingJobStatus Status { get; set; }
    public DateTimeOffset? PublishedAt { get; set; }
    [MaxLength(1000)] public string? PostUrl { get; set; }
    [Timestamp] public byte[] Version { get; set; } = Array.Empty<byte>();

    public PublishingJobStatus StatusAt(DateTimeOffset now) =>
        Status == PublishingJobStatus.Scheduled && ScheduledAt <= now
            ? PublishingJobStatus.WaitingForUser : Status;
}
