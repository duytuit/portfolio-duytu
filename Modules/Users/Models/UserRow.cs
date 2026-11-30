namespace PortfolioMvc.Modules.Users.Models;

public sealed record UserRow(int Id, string Username, string Role, bool IsActive);
