namespace PortfolioMvc.Common;

public sealed record PaginatedResult<T>(IReadOnlyList<T> Items, int CurrentPage, int TotalPages, int TotalItems);
