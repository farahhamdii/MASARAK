using Masarak.Application.Interfaces;
using Masarak.Application.Models.Auth;
using MediatR;

namespace Masarak.Application.Features.Auth.ResetPassword;

public class ResetPasswordHandler : IRequestHandler<ResetPasswordCommand, AuthActionResult>
{
    private readonly IIdentityService _identityService;

    public ResetPasswordHandler(IIdentityService identityService)
    {
        _identityService = identityService;
    }

    public async Task<AuthActionResult> Handle(
        ResetPasswordCommand request,
        CancellationToken cancellationToken)
    {
        return await _identityService.ResetPasswordAsync(
            request.Email,
            request.Code,
            request.NewPassword,
            cancellationToken);
    }
}
