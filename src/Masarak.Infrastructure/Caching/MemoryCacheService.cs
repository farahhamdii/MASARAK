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
            // The expiry is stored with the counter so later increments don't extend it.
            if (!_cache.TryGetValue(key, out Counter? counter) || counter is null)
                counter = new Counter(0, DateTimeOffset.UtcNow.Add(ttl));

            var next = counter with { Value = counter.Value + 1 };
            _cache.Set(key, next, next.ExpiresAt);

            return Task.FromResult(next.Value);
        }
    }

    public Task RemoveAsync(string key, CancellationToken cancellationToken)
    {
        _cache.Remove(key);
        return Task.CompletedTask;
    }

    private sealed record Counter(long Value, DateTimeOffset ExpiresAt);
}
