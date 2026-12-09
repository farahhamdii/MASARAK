using FluentValidation;

namespace Masarak.Application.Features.Auth.Register;

public class RegisterCandidateValidator: AbstractValidator<RegisterCandidateCommand>
{
    public RegisterCandidateValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty()
            .MaximumLength(150);

        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(255);

        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(8);
    }
}