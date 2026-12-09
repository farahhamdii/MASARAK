using Masarak.Application.Interfaces;
using MediatR;

namespace Masarak.Application.Features.Auth.Logout;

public class LogoutHandler: IRequestHandler<LogoutCommand, bool>
{
    private readonly IIdentityService _identityService;

    public LogoutHandler(IIdentityService identityService)
    {
        _identityService = identityService;
    }

    public async Task<bool> Handle(
        LogoutCommand request,
        CancellationToken cancellationToken)
    {
        return await _identityService.LogoutAsync(
            request.RefreshToken,
            request.UserId,
            cancellationToken);
    }
}