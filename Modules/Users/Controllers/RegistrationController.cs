using System.Data;
using System.Globalization;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using PortfolioMvc.Modules.SocialPublishing.Data;
using PortfolioMvc.Modules.Users.Models;
using PortfolioMvc.Modules.Users.Services;

namespace PortfolioMvc.Modules.Users.Controllers;

[Route("admin/register")]
[AutoValidateAntiforgeryToken]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class RegistrationController : Controller
{
    private readonly SocialPublishingDb _db;
    private readonly IConfiguration _configuration;

    public RegistrationController(SocialPublishingDb db, IConfiguration configuration)
    {
        _db = db;
        _configuration = configuration;
    }

    [HttpGet]
    public async Task<IActionResult> Register(CancellationToken ct)
    {
        if (!Request.IsHttps) return NotFound();
        return RegistrationView(new RegisterUserInput(), !await _db.AdminUsers.AnyAsync(ct));
    }

    [HttpPost, RequestSizeLimit(8192)]
    public async Task<IActionResult> Register(RegisterUserInput input,
        [FromServices] IPasswordHasher<AdminUser> hasher, [FromServices] AdminLoginLimiter limiter,
        CancellationToken ct)
    {
        if (!Request.IsHttps) return NotFound();
        if (!limiter.TryAcquire(HttpContext.Connection.RemoteIpAddress))
            return StatusCode(StatusCodes.Status429TooManyRequests, "Vui lòng thử lại sau.");
        if (!ModelState.IsValid)
            return RegistrationView(input, !await _db.AdminUsers.AnyAsync(ct));

        var user = new AdminUser { Username = input.Username, NormalizedUsername = input.Username.ToUpperInvariant() };
        user.PasswordHash = hasher.HashPassword(user, input.Password);
        try
        {
            await using var transaction = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
            // Hold the table lock until commit so concurrent registrations cannot both observe an empty table.
            var first = !await _db.AdminUsers
                .FromSqlRaw("SELECT * FROM [dbo].[AdminUsers] WITH (TABLOCKX, HOLDLOCK)")
                .AnyAsync(ct);
            var bootstrapKey = _configuration["SocialPublishing:AdminAccessKey"];
            if (first && bootstrapKey is { Length: >= 32 } && !KeyMatches(bootstrapKey, input.AccessKey))
            {
                ModelState.AddModelError("", "Khóa khởi tạo không hợp lệ.");
                return RegistrationView(input, first);
            }

            user.Role = first ? AdminUser.SuperAdmin : AdminUser.Editor;
            user.IsActive = first;
            _db.AdminUsers.Add(user);
            await _db.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
        }
        catch (DbUpdateException error) when (error.InnerException is SqlException { Number: 2601 or 2627 })
        {
            ModelState.AddModelError("", "Tên đăng nhập đã tồn tại.");
            return RegistrationView(input, false);
        }

        if (!user.IsActive)
        {
            TempData["RegistrationNotice"] = "Đăng ký thành công. Tài khoản đang chờ quản trị viên kích hoạt.";
            return RedirectToAction("Login", "SocialPublishing");
        }

        var identity = new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString(CultureInfo.InvariantCulture)),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role)
        }, UsersModule.Scheme);
        await HttpContext.SignInAsync(UsersModule.Scheme, new ClaimsPrincipal(identity));
        return RedirectToAction("Index", "Users");
    }

    private ViewResult RegistrationView(RegisterUserInput input, bool first)
    {
        ViewData["FirstAccount"] = first;
        ViewData["RequireAccessKey"] = first && _configuration["SocialPublishing:AdminAccessKey"] is { Length: >= 32 };
        return View("~/Modules/Users/Views/Register.cshtml", input);
    }

    private static bool KeyMatches(string expected, string? provided) =>
        provided is not null && CryptographicOperations.FixedTimeEquals(
            SHA256.HashData(Encoding.UTF8.GetBytes(expected)),
            SHA256.HashData(Encoding.UTF8.GetBytes(provided)));
}
