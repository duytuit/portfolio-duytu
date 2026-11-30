using PortfolioMvc.Infrastructure.Caching;
using PortfolioMvc.Infrastructure.Persistence.AdoHelper;
using PortfolioMvc.Infrastructure.Persistence.BaseRepository;
using PortfolioMvc.Modules.SocialPublishing.Data;
using PortfolioMvc.Modules.SocialPublishing.Models;

namespace PortfolioMvc.Infrastructure.Persistence.Repositories;

public sealed class SocialPlatformRepository
{
    private const string CatalogKey = "social:platforms:v1";
    private readonly IBaseRepository<SocialPlatform> _platforms;
    private readonly SocialPublishingDb _db;
    private readonly SqlHelpers _sql;
    private readonly CacheService _cache;

    public SocialPlatformRepository(IBaseRepository<SocialPlatform> platforms, SocialPublishingDb db,
        SqlHelpers sql, CacheService cache)
    {
        _platforms = platforms;
        _db = db;
        _sql = sql;
        _cache = cache;
    }

    public Task<List<SocialPlatformSummary>> GetCatalogAsync(CancellationToken ct) =>
        _cache.GetOrCreateAsync(CatalogKey, TimeSpan.FromSeconds(30), token =>
            _sql.QueryAsync("SELECT [Id], [PlatformName], [IsActive] FROM [social].[SocialPlatforms] ORDER BY [PlatformName], [Id]",
                row => new SocialPlatformSummary(row.GetInt32(0), row.GetString(1), row.GetBoolean(2)), token), ct);

    public async Task<bool> SetActiveAsync(int id, bool active, CancellationToken ct)
    {
        var platform = await _platforms.FindAsync(id, ct);
        if (platform is null) return false;
        platform.IsActive = active;
        await _db.SaveChangesAsync(ct);
        await _cache.RemoveAsync(CatalogKey, CancellationToken.None);
        return true;
    }
}
