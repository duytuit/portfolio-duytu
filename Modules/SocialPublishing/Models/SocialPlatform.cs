using System.ComponentModel.DataAnnotations;

namespace PortfolioMvc.Modules.SocialPublishing.Models;

public sealed class SocialPlatform
{
    public int Id { get; set; }
    [Required, MaxLength(80)] public string PlatformName { get; set; } = "";
    [Required, MaxLength(40)] public string PlatformType { get; set; } = "";
    [MaxLength(500)] public string ApiBaseUrl { get; set; } = "";
    [MaxLength(256)] public string ClientId { get; set; } = "";
    [MaxLength(500)] public string RedirectUri { get; set; } = "";
    [MaxLength(256)] public string SupportedCapabilities { get; set; } = "Manual";
    public int? MaxVideoDuration { get; set; }
    public long? MaxFileSize { get; set; }
    [MaxLength(256)] public string SupportedAspectRatios { get; set; } = "";
    [MaxLength(256)] public string SupportedVideoFormats { get; set; } = "";
    public bool IsActive { get; set; } = true;
}
