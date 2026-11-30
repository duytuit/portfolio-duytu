using System.ComponentModel.DataAnnotations;

namespace PortfolioMvc.Modules.Users.Models;

public sealed class AdminUser
{
    public const string SuperAdmin = "SuperAdmin";
    public const string Administrator = "Administrator";
    public const string Editor = "Editor";

    public int Id { get; set; }
    [MaxLength(64)] public string Username { get; set; } = "";
    [MaxLength(64)] public string NormalizedUsername { get; set; } = "";
    [MaxLength(512)] public string PasswordHash { get; set; } = "";
    [MaxLength(32)] public string Role { get; set; } = Editor;
    public bool IsActive { get; set; } = true;
}

public sealed class RegisterUserInput
{
    [Required, RegularExpression("[a-zA-Z0-9._-]{3,64}")] public string Username { get; set; } = "";
    [Required, StringLength(128, MinimumLength = 6, ErrorMessage = "Mật khẩu phải có từ 6 đến 128 ký tự.")] public string Password { get; set; } = "";
    [Required, Compare(nameof(Password))] public string ConfirmPassword { get; set; } = "";
    [StringLength(512)] public string? AccessKey { get; set; }
}

public sealed class CreateUserInput
{
    [Required, RegularExpression("[a-zA-Z0-9._-]{3,64}")] public string Username { get; set; } = "";
    [Required, StringLength(128, MinimumLength = 12)] public string Password { get; set; } = "";
    [Required, RegularExpression("Administrator|Editor")] public string Role { get; set; } = AdminUser.Editor;
}

public sealed class LoginInput
{
    [StringLength(64)] public string? Username { get; set; }
    [StringLength(128)] public string? Password { get; set; }
    [StringLength(512)] public string? AccessKey { get; set; }
}
