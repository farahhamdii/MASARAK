using Google.Apis.Auth;
using Masarak.Application.Interfaces;
using Masarak.Application.Models.Auth;
using Microsoft.Extensions.Configuration;

namespace Masarak.Infrastructure.Identity;

public class GoogleTokenValidator : IGoogleTokenValidator
{
    private readonly string _clientId;

    public GoogleTokenValidator(IConfiguration configuration)
    {
        _clientId = configuration["Google:ClientId"]
            ?? throw new InvalidOperationException("Google:ClientId is missing.");
    }

    public async Task<GoogleUserInfo?> ValidateAsync(
        string idToken,
        CancellationToken cancellationToken)
    {
        try
        {
            // Verifies signature, expiry, issuer and that the token was issued for OUR client id.
            var payload = await GoogleJsonWebSignature.ValidateAsync(
                idToken,
                new GoogleJsonWebSignature.ValidationSettings
                {
                    Audience = new[] { _clientId }
                });

            return new GoogleUserInfo(
                payload.Subject,
                payload.Email,
                payload.EmailVerified,
                payload.Name);
        }
        catch (InvalidJwtException)
        {
            return null;
        }
    }
}
