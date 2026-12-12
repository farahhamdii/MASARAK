using Masarak.Application.Interfaces;
using Masarak.Application.Models.Auth;
using MediatR;

namespace Masarak.Application.Features.Auth.VerifyEmail;

public class VerifyEmailHandler : IRequestHandler<VerifyEmailCommand, AuthActionResult>
{
    private readonly IIdentityService _identityService;

    public VerifyEmailHandler(IIdentityService identityService)
    {
        _identityService = identityService;
    }

    public async Task<AuthActionResult> Handle(
        VerifyEmailCommand request,
        CancellationToken cancellationToken)
    {
        return await _identityService.VerifyEmailAsync(
            request.Email,
            request.Code,
            cancellationToken);
    }
}
