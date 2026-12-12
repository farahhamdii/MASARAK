using Masarak.Application.Interfaces;
using Masarak.Application.Models.Auth;
using MediatR;

namespace Masarak.Application.Features.Auth.GoogleLogin;

public class GoogleLoginHandler : IRequestHandler<GoogleLoginCommand, LoginResult>
{
    private readonly IGoogleTokenValidator _googleTokenValidator;
    private readonly IIdentityService _identityService;

    public GoogleLoginHandler(
        IGoogleTokenValidator googleTokenValidator,
        IIdentityService identityService)
    {
        _googleTokenValidator = googleTokenValidator;
        _identityService = identityService;
    }

    public async Task<LoginResult> Handle(
        GoogleLoginCommand request,
        CancellationToken cancellationToken)
    {
        var googleUser = await _googleTokenValidator.ValidateAsync(
            request.IdToken,
            cancellationToken);

        if (googleUser == null)
        {
            return new LoginResult
            {
                Succeeded = false,
                Errors = new List<string> { "Invalid Google token." }
            };
        }

        return await _identityService.LoginWithGoogleAsync(
            googleUser,
            cancellationToken);
    }
}
