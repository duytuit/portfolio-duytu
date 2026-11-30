using PortfolioMvc.Modules.Users;

namespace PortfolioMvc.Configuration;

public static class WebServiceExtensions
{
    public static IServiceCollection AddPortfolioWeb(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddControllersWithViews();
        services.AddAdminUsers(configuration);
        return services;
    }
}
