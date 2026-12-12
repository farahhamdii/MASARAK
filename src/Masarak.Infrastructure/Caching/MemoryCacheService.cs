using Masarak.Application.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace Masarak.Infrastructure.Caching;

/// <summary>
/// In-memory fallback so the app runs without Redis (dev only, single instance).
/// Replaced automatically once BE4 registers the Redis ICacheService before AddInfrastructure.
/// </summary>
public class MemoryCacheService : ICacheService
{
    private readonly IMemoryCache _cache;
    private readonly object _lock = new();

    public MemoryCacheService(IMemoryCache cache)
    {
        _cache = cache;
    }

    public Task<string?> GetStringAsync(string key, CancellationToken cancellationToken) =>
        Task.FromResult(_cache.TryGetValue(key, out string? value) ? value : null);

    public Task SetStringAsync(string key, string value, TimeSpan ttl, CancellationToken cancellationToken)
    {
        _cache.Set(key, value, ttl);
        return Task.CompletedTask;
    }

    public Task<bool> SetIfNotExistsAsync(string key, string value, TimeSpan ttl, CancellationToken cancellationToken)
    {
        lock (_lock)
        {
            if (_cache.TryGetValue(key, out _))
                return Task.FromResult(false);

            _cache.Set(key, value, ttl);
            return Task.FromResult(true);
        }
    }

    public Task<long> IncrementAsync(string key, TimeSpan ttl, CancellationToken cancellationToken)
    {
        lock (_lock)
        {
            var current = _cache.TryGetValue(key, out long existing) ? existing : 0;
            var next = current + 1;

            // Keep the original expiry window: only set TTL when the key is created.
            if (current == 0)
                _cache.Set(key, next, ttl);
            else
                _cache.Set(key, next, new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = ttl
                });

            return Task.FromResult(next);
        }
    }

    public Task RemoveAsync(string key, CancellationToken cancellationToken)
    {
        _cache.Remove(key);
        return Task.CompletedTask;
    }
}
