using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PortfolioMvc.Modules.SocialPublishing.Data;
using PortfolioMvc.Modules.Users.Models;
using PortfolioMvc.Modules.Users.Services;
using System.Security.Claims;

namespace PortfolioMvc.Modules.Users;

public static class UsersModule
{
    public const string Scheme = "AdminPortal";
    public const string AdministratorPolicy = "ManageAdminUsers";
    public const string RoutePrefix = "admin/users";

    public static IServiceCollection AddAdminUsers(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IPasswordHasher<AdminUser>, PasswordHasher<AdminUser>>();
        services.AddSingleton<AdminLoginLimiter>();
        services.AddAuthentication().AddCookie(Scheme, options =>
        {
            options.LoginPath = $"/{SocialPublishing.SocialPublishingModule.RoutePrefix}/login";
            options.AccessDeniedPath = $"/{RoutePrefix}/denied";
            options.Cookie.Name = "__Secure-AdminPortal";
            options.Cookie.Path = "/admin";
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            options.Cookie.HttpOnly = true;
            options.Cookie.SameSite = SameSiteMode.Strict;
            options.ExpireTimeSpan = TimeSpan.FromHours(2);
            options.SlidingExpiration = false;
            options.Events.OnValidatePrincipal = async context =>
            {
                var principal = context.Principal;
                var id = principal?.FindFirstValue(ClaimTypes.NameIdentifier);
                var valid = false;
                if (id == "bootstrap")
                {
                    var key = configuration["SocialPublishing:AdminAccessKey"];
                    valid = key is { Length: >= 32 } &&
                        principal?.FindFirstValue("bootstrap-version") == BootstrapVersion(key);
                }
                else if (int.TryParse(id, out var userId))
                {
                    var db = context.HttpContext.RequestServices.GetRequiredService<SocialPublishingDb>();
                    var user = await db.AdminUsers.AsNoTracking().FirstOrDefaultAsync(
                        x => x.Id == userId && x.IsActive, context.HttpContext.RequestAborted);
                    valid = user is not null && principal?.IsInRole(user.Role) == true;
                }
                if (!valid)
                {
                    context.RejectPrincipal();
                    await context.HttpContext.SignOutAsync(Scheme);
                }
            };
        });
        services.AddAuthorization(options => options.AddPolicy(AdministratorPolicy, policy =>
            policy.AddAuthenticationSchemes(Scheme).RequireRole(AdminUser.SuperAdmin, AdminUser.Administrator)));
        return services;
    }

    public static string BootstrapVersion(string key) =>
        Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(key)));
}
