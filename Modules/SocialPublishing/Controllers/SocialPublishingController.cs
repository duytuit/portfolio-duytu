using System.Security.Claims;
using PortfolioMvc.Infrastructure.Persistence.Repositories;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioMvc.Modules.SocialPublishing.Data;
using PortfolioMvc.Modules.SocialPublishing.Models;
using PortfolioMvc.Modules.SocialPublishing.Services;

using PortfolioMvc.Modules.Users;
using PortfolioMvc.Modules.Users.Models;
using PortfolioMvc.Modules.Users.Services;

namespace PortfolioMvc.Modules.SocialPublishing.Controllers;

[Route(SocialPublishingModule.RoutePrefix)]
[Authorize(Policy = SocialPublishingModule.Policy)]
[AutoValidateAntiforgeryToken]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class SocialPublishingController : Controller
{
    private const string Views = "~/Modules/SocialPublishing/Views/";
    private readonly IConfiguration _configuration;
    private readonly SocialPlatformRepository _platforms;

    public SocialPublishingController(IConfiguration configuration, SocialPlatformRepository platforms)
    {
        _configuration = configuration;
        _platforms = platforms;
    }

    [AllowAnonymous, HttpGet(UsersModule.LoginPath)]
    public IActionResult Login() => Request.IsHttps ? LoginView() : NotFound();

    [AllowAnonymous, HttpPost(UsersModule.LoginPath)]
    [RequestSizeLimit(8192)]
    public async Task<IActionResult> Login(LoginInput input, [FromServices] AdminUserRepository users,
        [FromServices] IPasswordHasher<AdminUser> hasher, [FromServices] AdminLoginLimiter limiter,
        CancellationToken ct)
    {
        if (!Request.IsHttps) return NotFound();
        if (!limiter.TryAcquire(HttpContext.Connection.RemoteIpAddress))
        {
            Response.StatusCode = StatusCodes.Status429TooManyRequests;
            Response.Headers["Retry-After"] = "300";
            ModelState.AddModelError("", "Đã có quá nhiều lần đăng nhập. Vui lòng thử lại sau.");
            return LoginView();
        }

        var key = _configuration["SocialPublishing:AdminAccessKey"];
        string? id = null;
        string? role = null;
        var claims = new List<Claim>();
        if (ModelState.IsValid && input.AccessKey is not null && key is { Length: >= 32 }
            && CryptographicOperations.FixedTimeEquals(SHA256.HashData(Encoding.UTF8.GetBytes(input.AccessKey)),
                SHA256.HashData(Encoding.UTF8.GetBytes(key))))
        {
            id = "bootstrap";
            role = AdminUser.Administrator;
            claims.Add(new Claim(ClaimTypes.Name, "Quản trị viên"));
            claims.Add(new Claim("bootstrap-version", UsersModule.BootstrapVersion(key)));
        }
        else if (ModelState.IsValid && input.Username is not null && input.Password is not null)
        {
            var user = await users.FindByUsernameAsync(input.Username, ct);
            if (user is { IsActive: true, Role: AdminUser.SuperAdmin or AdminUser.Administrator or AdminUser.Editor } &&
                hasher.VerifyHashedPassword(user, user.PasswordHash, input.Password) != PasswordVerificationResult.Failed)
            {
                id = user.Id.ToString(System.Globalization.CultureInfo.InvariantCulture);
                role = user.Role;
                claims.Add(new Claim(ClaimTypes.Name, user.Username));
            }
        }
        if (id is null || role is null)
        {
            ModelState.Clear();
            ModelState.AddModelError("", "Thông tin đăng nhập không hợp lệ.");
            return LoginView();
        }

        claims.Add(new Claim(ClaimTypes.NameIdentifier, id));
        claims.Add(new Claim(ClaimTypes.Role, role));
        var identity = new ClaimsIdentity(claims, UsersModule.Scheme);
        await HttpContext.SignInAsync(UsersModule.Scheme, new ClaimsPrincipal(identity));
        return role is AdminUser.SuperAdmin or AdminUser.Administrator
            ? RedirectToAction("Index", "Users")
            : RedirectToAction(nameof(Index));
    }

    private IActionResult LoginView()
    {
        ViewData["BootstrapEnabled"] = _configuration["SocialPublishing:AdminAccessKey"] is { Length: >= 32 };
        return View(Views + "Login.cshtml");
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(UsersModule.Scheme);
        return RedirectToAction(nameof(Login));
    }

    [HttpGet("")]
    public Task<IActionResult> Index([FromServices] SocialPublishingDb db, CancellationToken ct) =>
        Dashboard(db, new SocialAccountInput(), ct);

    [HttpPost("accounts")]
    public async Task<IActionResult> AddAccount(SocialAccountInput input,
        [FromServices] ISocialAccountService accounts, [FromServices] SocialPublishingDb db, CancellationToken ct)
    {
        if (ModelState.IsValid)
        {
            var error = await accounts.AddManualAsync(input, ct);
            if (error is null) return RedirectToAction(nameof(Index));
            ModelState.AddModelError("", error);
        }
        return await Dashboard(db, input, ct);
    }

    [HttpPost("accounts/{id:int}/active")]
    public async Task<IActionResult> SetAccountActive(int id, [FromForm] bool active,
        [FromServices] ISocialAccountService accounts, CancellationToken ct) =>
        ModelState.IsValid && await accounts.SetActiveAsync(id, active, ct)
            ? RedirectToAction(nameof(Index)) : NotFound();

    [HttpPost("platforms/{id:int}/active")]
    public async Task<IActionResult> SetPlatformActive(int id, [FromForm] bool active, CancellationToken ct)
    {
        if (!ModelState.IsValid) return BadRequest();
        return await _platforms.SetActiveAsync(id, active, ct)
            ? RedirectToAction(nameof(Index)) : NotFound();
    }

    [HttpGet("settings")]
    public Task<IActionResult> Settings([FromServices] SocialPublishingDb db, CancellationToken ct) =>
        SettingsView(db, new SocialGroupInput(), new PublishingPresetInput(), ct);

    [HttpPost("groups")]
    public async Task<IActionResult> AddGroup(SocialGroupInput group,
        [FromServices] SocialPublishingDb db, CancellationToken ct)
    {
        if (ModelState.IsValid && await AccountsAvailable(db, group.AccountIds, ct))
        {
            db.SocialAccountGroups.Add(new SocialAccountGroup
            {
                Name = group.Name.Trim(),
                Members = group.AccountIds.Distinct()
                    .Select(id => new SocialAccountGroupMember { AccountId = id }).ToList()
            });
            await db.SaveChangesAsync(ct);
            return RedirectToAction(nameof(Settings));
        }

        if (ModelState.IsValid) ModelState.AddModelError("", "Tài khoản đã tắt hoặc không tồn tại.");
        return await SettingsView(db, group, new PublishingPresetInput(), ct);
    }

    [HttpPost("presets")]
    [RequestSizeLimit(128 * 1024)]
    public async Task<IActionResult> AddPreset(PublishingPresetInput preset,
        [FromServices] SocialPublishingDb db, CancellationToken ct)
    {
        if (!ModelState.IsValid) return await SettingsView(db, new SocialGroupInput(), preset, ct);

        var activePlatforms = await db.SocialPlatforms.Where(x => x.IsActive).Select(x => x.Id).ToListAsync(ct);
        if (!await AccountsAvailable(db, preset.AccountIds, ct) ||
            (preset.GroupId.HasValue && !await db.SocialAccountGroupMembers.AnyAsync(x =>
                x.GroupId == preset.GroupId && x.Account.IsActive && x.Account.Platform.IsActive, ct)) ||
            preset.Captions.Keys.Except(activePlatforms).Any())
        {
            ModelState.AddModelError("", "Kiểm tra lại nhóm, tài khoản và nền tảng đang bật.");
            return await SettingsView(db, new SocialGroupInput(), preset, ct);
        }

        db.PublishingPresets.Add(new PublishingPreset
        {
            Name = preset.Name.Trim(),
            GroupId = preset.GroupId,
            Accounts = preset.AccountIds.Distinct()
                .Select(id => new PublishingPresetAccount { AccountId = id }).ToList(),
            AutoPublish = preset.AutoPublish,
            Timing = preset.Timing,
            RequireApproval = preset.RequireApproval,
            DailyPostLimit = preset.DailyPostLimit,
            MinimumIntervalMinutes = preset.MinimumIntervalMinutes,
            WindowStart = preset.WindowStart,
            WindowEnd = preset.WindowEnd,
            TimeZone = preset.TimeZone,
            RetryLimit = preset.RetryLimit,
            Privacy = preset.Privacy,
            CommercialDisclosure = preset.CommercialDisclosure,
            AIContentDisclosure = preset.AIContentDisclosure,
            CollectAnalytics = preset.CollectAnalytics,
            CaptionOverridesJson = JsonSerializer.Serialize(preset.Captions
                .Where(x => !string.IsNullOrWhiteSpace(x.Value)).ToDictionary(x => x.Key, x => x.Value!.Trim()))
        });
        await db.SaveChangesAsync(ct);
        return RedirectToAction(nameof(Settings));
    }

    private static async Task<bool> AccountsAvailable(SocialPublishingDb db, int[] accountIds, CancellationToken ct)
    {
        var ids = accountIds.Distinct().ToArray();
        return ids.Length == await db.SocialAccounts.CountAsync(
            x => ids.Contains(x.Id) && x.IsActive && x.Platform.IsActive, ct);
    }

    private async Task<IActionResult> SettingsView(SocialPublishingDb db, SocialGroupInput group,
        PublishingPresetInput preset, CancellationToken ct)
    {
        var accounts = await db.SocialAccounts.AsNoTracking().Include(x => x.Platform)
            .Where(x => x.IsActive && x.Platform.IsActive).OrderBy(x => x.AccountName).ToListAsync(ct);
        var groups = await db.SocialAccountGroups.AsNoTracking().Include(x => x.Members)
            .OrderBy(x => x.Name).ToListAsync(ct);
        var presets = await db.PublishingPresets.AsNoTracking().Include(x => x.Group).Include(x => x.Accounts)
            .OrderBy(x => x.Name).ToListAsync(ct);
        var platforms = (await _platforms.GetCatalogAsync(ct)).Where(x => x.IsActive).ToArray();
        return View(Views + "Settings.cshtml", new PublishingSettingsPage(accounts, groups, presets, platforms, group, preset));
    }

    private async Task<IActionResult> Dashboard(SocialPublishingDb db, SocialAccountInput input, CancellationToken ct)
    {
        var platforms = await _platforms.GetCatalogAsync(ct);
        var accounts = await db.SocialAccounts.AsNoTracking().Include(x => x.Platform)
            .OrderByDescending(x => x.Priority).ThenBy(x => x.AccountName).ToListAsync(ct);
        return View(Views + "Index.cshtml", new SocialDashboard(platforms, accounts, input));
    }
}
