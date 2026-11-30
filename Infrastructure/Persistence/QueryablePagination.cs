using Microsoft.EntityFrameworkCore;
using PortfolioMvc.Common;

namespace PortfolioMvc.Infrastructure.Persistence;

public static class QueryablePagination
{
    public static async Task<PaginatedResult<T>> ToPageAsync<T>(this IQueryable<T> query,
        int page, int pageSize, CancellationToken cancellationToken)
    {
        if (pageSize < 1) throw new ArgumentOutOfRangeException(nameof(pageSize));
        var count = await query.CountAsync(cancellationToken);
        var totalPages = Math.Max(1, (int)Math.Ceiling(count / (double)pageSize));
        var currentPage = Math.Clamp(page, 1, totalPages);
        var items = await query.Skip((currentPage - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
        return new PaginatedResult<T>(items, currentPage, totalPages, count);
    }
}
