using Masarak.Application.Models.Auth;

namespace Masarak.Application.Interfaces;

public interface IIdentityService
{
    Task<RegisterCandidateResult> RegisterCandidateAsync(
        string fullName,
        string email,
        string password,
        CancellationToken cancellationToken);

    Task<LoginResult> LoginAsync(
        string email,
        string password,
        CancellationToken cancellationToken);
    Task<LoginResult> RefreshAsync(
    string refreshToken,
    CancellationToken cancellationToken);

    Task<bool> LogoutAsync(
        string refreshToken,
        Guid userId,
        CancellationToken cancellationToken);
}