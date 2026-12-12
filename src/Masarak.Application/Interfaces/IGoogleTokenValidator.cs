using Masarak.Application.Models.Auth;

namespace Masarak.Application.Interfaces;

public interface IGoogleTokenValidator
{
    /// <summary>Returns null when the Google ID token is invalid.</summary>
    Task<GoogleUserInfo?> ValidateAsync(
        string idToken,
        CancellationToken cancellationToken);
}
