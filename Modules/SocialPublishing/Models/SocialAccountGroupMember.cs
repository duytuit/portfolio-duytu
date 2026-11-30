namespace PortfolioMvc.Modules.SocialPublishing.Models;

public sealed class SocialAccountGroupMember
{
    public int GroupId { get; set; }
    public int AccountId { get; set; }
    public SocialAccount Account { get; set; } = null!;
}
