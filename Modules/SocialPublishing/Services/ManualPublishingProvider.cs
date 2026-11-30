namespace PortfolioMvc.Modules.SocialPublishing.Services;

public interface ISocialPublishingProvider
{
    string? GetPublishingPage(string platformType);
    bool IsPostUrl(string platformType, string value);
}

public sealed class ManualPublishingProvider : ISocialPublishingProvider
{
    private static readonly IReadOnlyDictionary<string, (string Page, string[] Hosts)> Destinations =
        new Dictionary<string, (string, string[])>(StringComparer.OrdinalIgnoreCase)
        {
            ["tiktok"] = ("https://www.tiktok.com/", new[] { "tiktok.com" }),
            ["facebook-reels"] = ("https://www.facebook.com/", new[] { "facebook.com", "fb.watch" }),
            ["facebook-page"] = ("https://www.facebook.com/", new[] { "facebook.com", "fb.watch" }),
            ["youtube"] = ("https://studio.youtube.com/", new[] { "youtube.com", "youtu.be" }),
            ["instagram"] = ("https://www.instagram.com/", new[] { "instagram.com" }),
            ["threads"] = ("https://www.threads.com/", new[] { "threads.com", "threads.net" }),
            ["x"] = ("https://x.com/", new[] { "x.com", "twitter.com" })
        };

    public string? GetPublishingPage(string platformType) =>
        Destinations.TryGetValue(platformType, out var destination) ? destination.Page : null;

    public bool IsPostUrl(string platformType, string value) =>
        Destinations.TryGetValue(platformType, out var destination)
        && Uri.TryCreate(value, UriKind.Absolute, out var uri)
        && uri.Scheme == Uri.UriSchemeHttps && uri.IsDefaultPort && uri.UserInfo.Length == 0
        && uri.AbsolutePath.Length > 1 && destination.Hosts.Any(host =>
            uri.IdnHost.Equals(host, StringComparison.OrdinalIgnoreCase) ||
            uri.IdnHost.EndsWith("." + host, StringComparison.OrdinalIgnoreCase));
}
