using FluentValidation;

namespace Masarak.Application.Features.Auth.GoogleLogin;

public class GoogleLoginValidator : AbstractValidator<GoogleLoginCommand>
{
    public GoogleLoginValidator()
    {
        RuleFor(x => x.IdToken)
            .NotEmpty();
    }
}
