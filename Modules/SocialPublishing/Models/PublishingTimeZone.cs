namespace PortfolioMvc.Modules.SocialPublishing.Models;

public static class PublishingTimeZone
{
    public const string VietnamId = "Asia/Ho_Chi_Minh";
    private const string WindowsVietnamId = "SE Asia Standard Time";

    public static TimeZoneInfo Vietnam { get; } =
        Find(VietnamId) ?? Find(WindowsVietnamId)
        ?? TimeZoneInfo.CreateCustomTimeZone(VietnamId, TimeSpan.FromHours(7), VietnamId, VietnamId);

    public static TimeZoneInfo? Resolve(string id) =>
        id.Equals(VietnamId, StringComparison.OrdinalIgnoreCase) ||
        id.Equals(WindowsVietnamId, StringComparison.OrdinalIgnoreCase) ? Vietnam : Find(id);

    private static TimeZoneInfo? Find(string id)
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById(id);
        }
        catch (Exception error) when (error is TimeZoneNotFoundException or InvalidTimeZoneException)
        {
            return null;
        }
    }
}
