using System.ComponentModel.DataAnnotations;

namespace PortfolioMvc.Modules.SocialPublishing.Models;

public sealed class SocialAccountGroup
{
    public int Id { get; set; }
    [MaxLength(100)] public string Name { get; set; } = "";
    public List<SocialAccountGroupMember> Members { get; set; } = new();
}
