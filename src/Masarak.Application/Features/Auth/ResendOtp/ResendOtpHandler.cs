using Masarak.Application.Interfaces;
using Masarak.Application.Models.Auth;
using MediatR;

namespace Masarak.Application.Features.Auth.ResendOtp;

public class ResendOtpHandler : IRequestHandler<ResendOtpCommand, AuthActionResult>
{
    private readonly IIdentityService _identityService;

    public ResendOtpHandler(IIdentityService identityService)
    {
        _identityService = identityService;
    }

    public async Task<AuthActionResult> Handle(
        ResendOtpCommand request,
        CancellationToken cancellationToken)
    {
        return await _identityService.ResendOtpAsync(
            request.Email,
            cancellationToken);
    }
}
