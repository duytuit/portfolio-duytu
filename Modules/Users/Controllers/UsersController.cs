using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PortfolioMvc.Controllers;
using PortfolioMvc.Modules.Users.Models;
using PortfolioMvc.Infrastructure.Persistence.Repositories;

namespace PortfolioMvc.Modules.Users.Controllers;

[Route(UsersModule.RoutePrefix)]
[Authorize(Policy = UsersModule.AdministratorPolicy)]
[AutoValidateAntiforgeryToken]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class UsersController : Controller
{
    private const string ViewPath = "~/Modules/Users/Views/Index.cshtml";
    private readonly AdminUserRepository _users;

    public UsersController(AdminUserRepository users) => _users = users;

    [HttpGet("")]
    public async Task<IActionResult> Index(CancellationToken ct, int page = 1) =>
        View(ViewPath, await _users.GetPageAsync(page, ct));

    [HttpPost("")]
    [RequestSizeLimit(8192)]
    public async Task<IActionResult> Create(CreateUserInput input,
        [FromServices] IPasswordHasher<AdminUser> hasher, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            TempData["UserError"] = "Tên đăng nhập cần 3–64 ký tự hợp lệ và mật khẩu cần 12–128 ký tự.";
            return RedirectToAction(nameof(Index));
        }

        var user = new AdminUser
        {
            Username = input.Username,
            NormalizedUsername = input.Username.ToUpperInvariant(),
            Role = input.Role
        };
        user.PasswordHash = hasher.HashPassword(user, input.Password);
        var result = await _users.AddAsync(user, ct);
        return result.ToAdminAction(this, nameof(Index), UsersModule.Scheme);
    }

    [HttpPost("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromForm] string role, [FromForm] bool active, CancellationToken ct)
    {
        if (!ModelState.IsValid || role is not (AdminUser.Administrator or AdminUser.Editor))
            return BadRequest();
        if (User.FindFirstValue(ClaimTypes.NameIdentifier) == id.ToString(System.Globalization.CultureInfo.InvariantCulture))
            return Forbid(UsersModule.Scheme);

        var result = await _users.UpdateAsync(id, role, active, ct);
        return result.ToAdminAction(this, nameof(Index), UsersModule.Scheme);
    }

    [AllowAnonymous, HttpGet("denied")]
    public IActionResult Denied() => StatusCode(StatusCodes.Status403Forbidden, "Bạn không có quyền quản lý người dùng.");
}
