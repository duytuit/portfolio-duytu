using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;
using StackExchange.Redis;

namespace PortfolioMvc.Infrastructure.Caching;

public sealed class CacheService
{
    private readonly IMemoryCache _memory;
    private readonly RedisService? _redis;
    private readonly ILogger<CacheService> _logger;
    private readonly string _prefix;

    public CacheService(IMemoryCache memory, ILogger<CacheService> logger, string prefix, RedisService? redis)
    {
        _memory = memory;
        _logger = logger;
        _prefix = prefix;
        _redis = redis;
    }

    public async Task<T> GetOrCreateAsync<T>(string key, TimeSpan ttl,
        Func<CancellationToken, Task<T>> load, CancellationToken ct) where T : class
    {
        key = _prefix + ":" + key;
        if (_redis is null)
        {
            return (await _memory.GetOrCreateAsync(key, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = ttl;
                return load(ct);
            }))!;
        }

        try
        {
            var json = await _redis.GetAsync(key, ct);
            if (json is not null && JsonSerializer.Deserialize<T>(json) is { } cached)
                return cached;
        }
        catch (Exception error) when (error is RedisException or TimeoutException or JsonException)
        {
            _logger.LogDebug("Cache read skipped ({FailureType}).", error.GetType().Name);
            return await load(ct);
        }

        var value = await load(ct);
        try
        {
            await _redis.SetAsync(key, JsonSerializer.Serialize(value), ttl, ct);
        }
        catch (Exception error) when (error is RedisException or TimeoutException)
        {
            _logger.LogDebug("Cache write skipped ({FailureType}).", error.GetType().Name);
        }
        return value;
    }

    public async Task RemoveAsync(string key, CancellationToken ct)
    {
        key = _prefix + ":" + key;
        if (_redis is null)
        {
            _memory.Remove(key);
            return;
        }

        try
        {
            await _redis.RemoveAsync(key, ct);
        }
        catch (Exception error) when (error is RedisException or TimeoutException)
        {
            _logger.LogWarning("Cache invalidation skipped ({FailureType}).", error.GetType().Name);
        }
    }
}
