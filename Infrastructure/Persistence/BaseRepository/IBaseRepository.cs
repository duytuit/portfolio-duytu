namespace PortfolioMvc.Infrastructure.Persistence.BaseRepository;

public interface IBaseRepository<TEntity> where TEntity : class
{
    IQueryable<TEntity> Query();
    ValueTask<TEntity?> FindAsync(int id, CancellationToken ct);
}
