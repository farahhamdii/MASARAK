using Masarak.Application.Interfaces;
using Masarak.Application.Models.Auth;
using MediatR;

namespace Masarak.Application.Features.Auth.Refresh;

public class RefreshTokenHandler
    : IRequestHandler<RefreshTokenCommand, LoginResult>
{
    private readonly IIdentityService _identityService;

    public RefreshTokenHandler(IIdentityService identityService)
    {
        _identityService = identityService;
    }

    public async Task<LoginResult> Handle(
        RefreshTokenCommand request,
        CancellationToken cancellationToken)
    {
        return await _identityService.RefreshAsync(
            request.RefreshToken,
            cancellationToken);
    }
}