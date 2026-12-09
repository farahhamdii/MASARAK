using Masarak.Application.Models.Auth;

namespace Masarak.Application.Interfaces;

public interface ITokenService
{
    AccessTokenResult GenerateAccessToken(
        Guid userId,
        string email,
        IEnumerable<string> roles);

    string GenerateRefreshToken();

    string HashRefreshToken(string token);
}