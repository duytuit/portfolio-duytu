using System.ComponentModel.DataAnnotations;

namespace PortfolioMvc.Modules.SocialPublishing.Models;

public sealed class SocialGroupInput
{
    [Required, StringLength(100)] public string Name { get; set; } = "";
    [Required, MinLength(1), MaxLength(1000)] public int[] AccountIds { get; set; } = Array.Empty<int>();
}
