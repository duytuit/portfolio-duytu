namespace PortfolioMvc.Common;

public enum RepositoryOutcome { Success, Missing, Forbidden, Conflict }

public sealed record RepositoryResult(RepositoryOutcome Outcome, string? Message = null);
