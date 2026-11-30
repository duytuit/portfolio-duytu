using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using PortfolioMvc.Modules.SocialPublishing.Data;
using PortfolioMvc.Modules.SocialPublishing.Services;

using PortfolioMvc.Modules.Users;
using PortfolioMvc.Modules.Users.Models;

namespace PortfolioMvc.Modules.SocialPublishing;

public static class SocialPublishingModule
{
    public const string Policy = "SocialPublishingAdmin";
    public const string RoutePrefix = "admin/social-publishing";

    public static IServiceCollection AddSocialPublishingModule(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.AddAuthorization(options => options.AddPolicy(Policy, policy =>
            policy.AddAuthenticationSchemes(UsersModule.Scheme)
                .RequireRole(AdminUser.SuperAdmin, AdminUser.Administrator, AdminUser.Editor)
                .RequireAssertion(_ => configuration.GetValue<bool>("SocialPublishing:Enabled"))));
        services.AddScoped<ISocialAccountService, SocialAccountService>();
        services.AddScoped<PublishingVideoStore>();
        services.AddScoped<PublishingJobService>();
        services.AddSingleton<ISocialPublishingProvider, ManualPublishingProvider>();
        return services;
    }

    public static async Task WriteSocialPublishingMigrationAsync(this IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<SocialPublishingDb>();
        Console.WriteLine(db.GetService<IMigrator>().GenerateScript(options: MigrationsSqlGenerationOptions.Idempotent));
    }
}
