using Microsoft.EntityFrameworkCore;
using PortfolioMvc.Modules.SocialPublishing.Data;
using PortfolioMvc.Infrastructure.Persistence.Repositories;
using PortfolioMvc.Infrastructure.Persistence.AdoHelper;
using PortfolioMvc.Infrastructure.Persistence.BaseRepository;
using PortfolioMvc.Infrastructure.Persistence.Connects;
using PortfolioMvc.Infrastructure.Caching;
using Microsoft.Extensions.Caching.Memory;

namespace PortfolioMvc.Configuration;

public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddPortfolioInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connections = ConnectionStrings.FromConfiguration(configuration);
        services.AddSingleton(connections);
        services.AddDbContext<SocialPublishingDb>(options =>
            options.UseSqlServer(connections.SocialPublishing ?? "",
                sql => sql.MigrationsHistoryTable("__SocialPublishingMigrations")));
        services.AddSingleton<SqlServerConnectionFactory>();
        services.AddSingleton<SqlHelpers>();
        services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));
        services.AddScoped<AdminUserRepository>();
        services.AddScoped<SocialPlatformRepository>();
        services.AddMemoryCache();
        if (configuration.GetValue<bool>("Caching:UseRedis") && !string.IsNullOrWhiteSpace(connections.Redis))
            services.AddSingleton(_ => new RedisService(connections.Redis));
        services.AddSingleton(provider => new CacheService(provider.GetRequiredService<IMemoryCache>(),
            provider.GetRequiredService<ILogger<CacheService>>(),
            configuration["Caching:KeyPrefix"] ?? $"portfolio-duytu:{provider.GetRequiredService<IHostEnvironment>().EnvironmentName}",
            provider.GetService<RedisService>()));
        return services;
    }
}
