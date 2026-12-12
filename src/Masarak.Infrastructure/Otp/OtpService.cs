using Masarak.Application.Interfaces;
using Masarak.Application.Models.Auth;
using Microsoft.Extensions.Configuration;
using System.Security.Cryptography;
using System.Text;

namespace Masarak.Infrastructure.Otp;

public class OtpService : IOtpService
{
    private static readonly TimeSpan OtpTtl = TimeSpan.FromMinutes(5);
    private static readonly TimeSpan ResendCooldown = TimeSpan.FromSeconds(60);
    private const int MaxVerifyAttempts = 5;

    private readonly ICacheService _cache;
    private readonly byte[] _hashKey;

    public OtpService(ICacheService cache, IConfiguration configuration)
    {
        _cache = cache;

        var secret = configuration["Otp:HashKey"]
            ?? configuration["JwtSettings:SecretKey"]
            ?? throw new InvalidOperationException("OTP hash key is missing.");

        _hashKey = Encoding.UTF8.GetBytes(secret);
    }

    public async Task<OtpGenerateResult> GenerateAsync(
        string email,
        OtpPurpose purpose,
        CancellationToken cancellationToken)
    {
        // Atomic: only one request can pass the cooldown window.
        var cooldownSet = await _cache.SetIfNotExistsAsync(
            Key("cooldown", purpose, email),
            "1",
            ResendCooldown,
            cancellationToken);

        if (!cooldownSet)
        {
            return new OtpGenerateResult(
                false,
                null,
                $"Please wait {(int)ResendCooldown.TotalSeconds} seconds before requesting a new code.");
        }

        var code = RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");

        // Only the hash is stored, never the plain code.
        await _cache.SetStringAsync(
            Key("code", purpose, email),
            Hash(code, purpose, email),
            OtpTtl,
            cancellationToken);

        // A new code starts with a fresh attempts counter.
        await _cache.RemoveAsync(
            Key("attempts", purpose, email),
            cancellationToken);

        return new OtpGenerateResult(true, code, null);
    }

    public async Task<OtpVerifyResult> VerifyAsync(
        string email,
        OtpPurpose purpose,
        string code,
        CancellationToken cancellationToken)
    {
        var codeKey = Key("code", purpose, email);
        var attemptsKey = Key("attempts", purpose, email);

        var storedHash = await _cache.GetStringAsync(codeKey, cancellationToken);

        if (storedHash == null)
            return new OtpVerifyResult(false, "Code is invalid or expired.");

        var attempts = await _cache.IncrementAsync(
            attemptsKey,
            OtpTtl,
            cancellationToken);

        if (attempts > MaxVerifyAttempts)
        {
            await InvalidateAsync(codeKey, attemptsKey, cancellationToken);

            return new OtpVerifyResult(
                false,
                "Too many attempts. Please request a new code.");
        }

        var matches = CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(storedHash),
            Encoding.UTF8.GetBytes(Hash(code, purpose, email)));

        if (matches)
        {
            // Single use.
            await InvalidateAsync(codeKey, attemptsKey, cancellationToken);
            return new OtpVerifyResult(true, null);
        }

        if (attempts >= MaxVerifyAttempts)
        {
            await InvalidateAsync(codeKey, attemptsKey, cancellationToken);

            return new OtpVerifyResult(
                false,
                "Too many attempts. Please request a new code.");
        }

        return new OtpVerifyResult(false, "Code is invalid or expired.");
    }

    private async Task InvalidateAsync(
        string codeKey,
        string attemptsKey,
        CancellationToken cancellationToken)
    {
        await _cache.RemoveAsync(codeKey, cancellationToken);
        await _cache.RemoveAsync(attemptsKey, cancellationToken);
    }

    private string Hash(string code, OtpPurpose purpose, string email)
    {
        var data = Encoding.UTF8.GetBytes($"{purpose}:{Normalize(email)}:{code}");
        return Convert.ToHexString(HMACSHA256.HashData(_hashKey, data));
    }

    private static string Key(string kind, OtpPurpose purpose, string email) =>
        $"otp:{kind}:{purpose}:{Normalize(email)}";

    private static string Normalize(string email) =>
        email.Trim().ToLowerInvariant();
}
