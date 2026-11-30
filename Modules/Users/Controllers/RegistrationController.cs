using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PortfolioMvc.Common;
using PortfolioMvc.Infrastructure.Persistence.Repositories;
using PortfolioMvc.Modules.Users.Models;
using PortfolioMvc.Modules.Users.Services;

namespace PortfolioMvc.Modules.Users.Controllers;

[Route("admin/register")]
[AutoValidateAntiforgeryToken]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class RegistrationController : Controller
{
    private const string ViewPath = "~/Modules/Users/Views/Register.cshtml";
    private readonly AdminUserRepository _users;

    public RegistrationController(AdminUserRepository users) => _users = users;

    [HttpGet]
    public IActionResult Register() => Request.IsHttps ? View(ViewPath, new RegisterUserInput()) : NotFound();

    [HttpPost, RequestSizeLimit(8192)]
    public async Task<IActionResult> Register(RegisterUserInput input,
        [FromServices] IPasswordHasher<AdminUser> hasher, [FromServices] AdminLoginLimiter limiter,
        CancellationToken ct)
    {
        if (!Request.IsHttps) return NotFound();
        if (!limiter.TryAcquire(HttpContext.Connection.RemoteIpAddress))
            return StatusCode(StatusCodes.Status429TooManyRequests, "Vui lòng thử lại sau.");
        if (!ModelState.IsValid)
            return View(ViewPath, input);

        var user = new AdminUser
        {
            Username = input.Username,
            NormalizedUsername = input.Username.ToUpperInvariant(),
            Role = AdminUser.Pending,
            IsActive = false
        };
        user.PasswordHash = hasher.HashPassword(user, input.Password);
        var result = await _users.AddAsync(user, ct);
        if (result.Outcome != RepositoryOutcome.Success)
        {
            ModelState.AddModelError("", result.Message ?? "Không thể tạo tài khoản.");
            return View(ViewPath, input);
        }

        TempData["RegistrationNotice"] = "Đăng ký thành công. Tài khoản đang chờ quản trị viên cấp quyền và kích hoạt.";
        return RedirectToAction("Login", "SocialPublishing");
    }
}
