namespace PortfolioMvc.Modules.SocialPublishing.Models;

public sealed record PublishingSettingsPage(
    IReadOnlyList<SocialAccount> Accounts, IReadOnlyList<SocialAccountGroup> Groups,
    IReadOnlyList<PublishingPreset> Presets, IReadOnlyList<SocialPlatformSummary> Platforms,
    SocialGroupInput Group, PublishingPresetInput Preset);
