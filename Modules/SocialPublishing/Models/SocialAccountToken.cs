namespace PortfolioMvc.Modules.SocialPublishing.Models;

public sealed class SocialAccountToken
{
    public int AccountId { get; set; }
    public SocialAccount Account { get; set; } = null!;
    public string ProtectedAccessToken { get; set; } = "";
    public string? ProtectedRefreshToken { get; set; }
    public DateTimeOffset? TokenExpiresAt { get; set; }
}
