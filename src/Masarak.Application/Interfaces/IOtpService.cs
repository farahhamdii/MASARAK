using Masarak.Application.Models.Auth;

namespace Masarak.Application.Interfaces;

public enum OtpPurpose
{
    EmailVerification = 1,
    PasswordReset = 2
}

public interface IOtpService
{
    /// <summary>Creates a 6-digit code, stores only its hash (5 min TTL). Enforces a 60s resend cooldown.</summary>
    Task<OtpGenerateResult> GenerateAsync(
        string email,
        OtpPurpose purpose,
        CancellationToken cancellationToken);

    /// <summary>Checks the code. Max 5 attempts, single use.</summary>
    Task<OtpVerifyResult> VerifyAsync(
        string email,
        OtpPurpose purpose,
        string code,
        CancellationToken cancellationToken);
}
