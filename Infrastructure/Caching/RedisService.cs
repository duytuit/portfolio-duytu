using StackExchange.Redis;

namespace PortfolioMvc.Infrastructure.Caching;

public sealed class RedisService : IAsyncDisposable
{
    private readonly Lazy<Task<ConnectionMultiplexer>> _connection;

    public RedisService(string connectionString)
    {
        var options = ConfigurationOptions.Parse(connectionString);
        options.AbortOnConnectFail = false;
        options.ConnectRetry = 0;
        options.ConnectTimeout = 1500;
        options.AsyncTimeout = 1500;
        options.BacklogPolicy = BacklogPolicy.FailFast;
        _connection = new(() => ConnectionMultiplexer.ConnectAsync(options));
    }

    public async Task<string?> GetAsync(string key, CancellationToken ct)
    {
        var database = (await _connection.Value.WaitAsync(ct)).GetDatabase();
        return await database.StringGetAsync(key).WaitAsync(ct);
    }

    public async Task SetAsync(string key, string value, TimeSpan ttl, CancellationToken ct)
    {
        var database = (await _connection.Value.WaitAsync(ct)).GetDatabase();
        await database.StringSetAsync(key, value, ttl).WaitAsync(ct);
    }

    public async Task RemoveAsync(string key, CancellationToken ct)
    {
        var database = (await _connection.Value.WaitAsync(ct)).GetDatabase();
        await database.KeyDeleteAsync(key).WaitAsync(ct);
    }

    public async ValueTask DisposeAsync()
    {
        if (_connection.IsValueCreated)
        {
            try
            {
                (await _connection.Value).Dispose();
            }
            catch (Exception error) when (error is RedisException or TimeoutException)
            {
                // The connection failed before a disposable instance was created.
            }
        }
    }
}
