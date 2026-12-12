using Masarak.Application.Interfaces;
using Masarak.Application.Models.Auth;
using MediatR;

namespace Masarak.Application.Features.Auth.ForgotPassword;

public class ForgotPasswordHandler : IRequestHandler<ForgotPasswordCommand, AuthActionResult>
{
    private readonly IIdentityService _identityService;

    public ForgotPasswordHandler(IIdentityService identityService)
    {
        _identityService = identityService;
    }

    public async Task<AuthActionResult> Handle(
        ForgotPasswordCommand request,
        CancellationToken cancellationToken)
    {
        return await _identityService.ForgotPasswordAsync(
            request.Email,
            cancellationToken);
    }
}
