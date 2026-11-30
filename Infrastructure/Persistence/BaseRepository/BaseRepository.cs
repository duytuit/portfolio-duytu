using Microsoft.EntityFrameworkCore;
using PortfolioMvc.Modules.SocialPublishing.Data;

namespace PortfolioMvc.Infrastructure.Persistence.BaseRepository;

public sealed class BaseRepository<TEntity> : IBaseRepository<TEntity> where TEntity : class
{
    private readonly SocialPublishingDb _db;

    public BaseRepository(SocialPublishingDb db) => _db = db;

    public IQueryable<TEntity> Query() => _db.Set<TEntity>().AsNoTracking();

    public ValueTask<TEntity?> FindAsync(int id, CancellationToken ct) =>
        _db.Set<TEntity>().FindAsync(new object[] { id }, ct);
}
