using Microsoft.Extensions.Caching.Memory;
using System.Net;

namespace PortfolioMvc.Modules.Users.Services;

public sealed class AdminLoginLimiter : IDisposable
{
    private readonly MemoryCache _attempts = new(new MemoryCacheOptions { SizeLimit = 10_000 });
    private readonly object _gate = new();

    public bool TryAcquire(IPAddress? address)
    {
        var key = address?.ToString() ?? "unknown";
        lock (_gate)
        {
            var now = DateTimeOffset.UtcNow;
            if (!_attempts.TryGetValue(key, out Window window) || window.ExpiresAt <= now)
                window = new Window(0, now.AddMinutes(5));
            if (window.Count >= 10)
                return false;

            _attempts.Set(key, window with { Count = window.Count + 1 }, new MemoryCacheEntryOptions()
                .SetAbsoluteExpiration(window.ExpiresAt).SetSize(1));
            return true;
        }
    }

    public void Dispose() => _attempts.Dispose();
    private readonly record struct Window(int Count, DateTimeOffset ExpiresAt);
}
