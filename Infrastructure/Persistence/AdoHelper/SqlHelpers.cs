using Microsoft.Data.SqlClient;
using PortfolioMvc.Infrastructure.Persistence.Connects;

namespace PortfolioMvc.Infrastructure.Persistence.AdoHelper;

public sealed class SqlHelpers
{
    private readonly SqlServerConnectionFactory _factory;

    public SqlHelpers(SqlServerConnectionFactory factory) => _factory = factory;

    public async Task<List<T>> QueryAsync<T>(string sql, Func<SqlDataReader, T> map,
        CancellationToken ct, params SqlParameter[] parameters)
    {
        await using var connection = _factory.CreateConnection();
        await connection.OpenAsync(ct);
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.Parameters.AddRange(parameters);
        await using var reader = await command.ExecuteReaderAsync(ct);
        var rows = new List<T>();
        while (await reader.ReadAsync(ct))
            rows.Add(map(reader));
        return rows;
    }
}
