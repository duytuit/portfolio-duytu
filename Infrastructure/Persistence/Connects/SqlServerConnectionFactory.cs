using Microsoft.Data.SqlClient;

namespace PortfolioMvc.Infrastructure.Persistence.Connects;

public sealed class SqlServerConnectionFactory
{
    private readonly ConnectionStrings _connectionStrings;

    public SqlServerConnectionFactory(ConnectionStrings connectionStrings) => _connectionStrings = connectionStrings;

    public SqlConnection CreateConnection() => new(_connectionStrings.SocialPublishing
        ?? throw new InvalidOperationException("Configure a SQL Server connection for Social Publishing."));
}
