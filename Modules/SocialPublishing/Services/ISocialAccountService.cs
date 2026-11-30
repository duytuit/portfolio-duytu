using PortfolioMvc.Modules.SocialPublishing.Models;

namespace PortfolioMvc.Modules.SocialPublishing.Services;

public interface ISocialAccountService
{
    Task<string?> AddManualAsync(SocialAccountInput input, CancellationToken cancellationToken);
    Task<bool> SetActiveAsync(int id, bool active, CancellationToken cancellationToken);
}
