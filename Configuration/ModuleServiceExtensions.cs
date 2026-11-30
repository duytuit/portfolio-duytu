using PortfolioMvc.Modules.SocialPublishing;
using PortfolioMvc.Modules.TikTok;
using PortfolioMvc.Modules.VideoTrimmer;

namespace PortfolioMvc.Configuration;

public static class ModuleServiceExtensions
{
    public static IServiceCollection AddPortfolioModules(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddVideoTrimmerModule(configuration);
        services.AddTikTokModule(configuration);
        services.AddSocialPublishingModule(configuration);
        return services;
    }
}
