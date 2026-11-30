namespace PortfolioMvc.Modules.SocialPublishing.Models;

public sealed class PublishingPresetAccount
{
    public int PresetId { get; set; }
    public int AccountId { get; set; }
    public SocialAccount Account { get; set; } = null!;
}
