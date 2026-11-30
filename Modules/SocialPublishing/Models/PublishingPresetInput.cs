using System.ComponentModel.DataAnnotations;

namespace PortfolioMvc.Modules.SocialPublishing.Models;

public sealed class PublishingPresetInput : IValidatableObject
{
    [Required, StringLength(100)] public string Name { get; set; } = "";
    public int? GroupId { get; set; }
    [MaxLength(1000)] public int[] AccountIds { get; set; } = Array.Empty<int>();
    public bool AutoPublish { get; set; }
    [EnumDataType(typeof(PublishingTiming))] public PublishingTiming Timing { get; set; }
    public bool RequireApproval { get; set; } = true;
    [Range(1, 1000)] public int DailyPostLimit { get; set; } = 1;
    [Range(0, 10080)] public int MinimumIntervalMinutes { get; set; }
    public TimeSpan? WindowStart { get; set; }
    public TimeSpan? WindowEnd { get; set; }
    [Required, StringLength(128)] public string TimeZone { get; set; } = "Asia/Ho_Chi_Minh";
    [Range(0, 10)] public int RetryLimit { get; set; } = 3;
    [Required, RegularExpression("private|unlisted|public")] public string Privacy { get; set; } = "private";
    public bool CommercialDisclosure { get; set; }
    public bool AIContentDisclosure { get; set; }
    public bool CollectAnalytics { get; set; }
    public Dictionary<int, string?> Captions { get; set; } = new();

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (GroupId is null && AccountIds.Length == 0)
            yield return new ValidationResult("Chọn nhóm hoặc ít nhất một tài khoản.");
        if (WindowStart.HasValue != WindowEnd.HasValue || (WindowStart.HasValue &&
            (WindowStart == WindowEnd || WindowStart.Value < TimeSpan.Zero || WindowStart.Value.TotalDays >= 1
                || WindowEnd!.Value < TimeSpan.Zero || WindowEnd.Value.TotalDays >= 1)))
            yield return new ValidationResult("Nhập khung giờ hợp lệ với hai mốc khác nhau.");
        if (!IsValidTimeZone(TimeZone))
            yield return new ValidationResult("Múi giờ không hợp lệ.");
        if (Captions.Values.Any(value => value?.Length > 5000))
            yield return new ValidationResult("Caption mỗi nền tảng tối đa 5000 ký tự.");
    }

    private static bool IsValidTimeZone(string id)
    {
        try
        {
            TimeZoneInfo.FindSystemTimeZoneById(id);
            return true;
        }
        catch (Exception error) when (error is TimeZoneNotFoundException or InvalidTimeZoneException)
        {
            return false;
        }
    }
}
