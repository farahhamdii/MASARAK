namespace Masarak.Application.Interfaces;

/// <summary>
/// Minimal cache abstraction (owned by BE4 - Redis implementation).
/// If BE4's interface has different member names, adapt OtpService only.
/// </summary>
public interface ICacheService
{
    Task<string?> GetStringAsync(string key, CancellationToken cancellationToken);

    Task SetStringAsync(string key, string value, TimeSpan ttl, CancellationToken cancellationToken);

    /// <summary>Atomic SET NX. Returns true if the key was created.</summary>
    Task<bool> SetIfNotExistsAsync(string key, string value, TimeSpan ttl, CancellationToken cancellationToken);

    /// <summary>Atomic INCR. TTL is applied when the key is first created.</summary>
    Task<long> IncrementAsync(string key, TimeSpan ttl, CancellationToken cancellationToken);

    Task RemoveAsync(string key, CancellationToken cancellationToken);
}
