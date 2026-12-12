using FluentValidation;

namespace Masarak.Application.Features.Recruiters.Register;

public class RegisterRecruiterValidator : AbstractValidator<RegisterRecruiterCommand>
{
    public RegisterRecruiterValidator()
    {
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(255);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8);
        RuleFor(x => x.JobTitle).NotEmpty().MaximumLength(150);
        RuleFor(x => x.CompanyName).NotEmpty().MaximumLength(200);

        // الرقم الضريبي المصري 9 أرقام، عدّل الشرط حسب اللي تحتاجه
        RuleFor(x => x.TaxId).NotEmpty().Matches(@"^\d{9}$")
            .WithMessage("Tax ID must be 9 digits.");

        RuleFor(x => x.Website)
            .Must(u => Uri.TryCreate(u, UriKind.Absolute, out _))
            .When(x => !string.IsNullOrWhiteSpace(x.Website))
            .WithMessage("Website must be a valid absolute URL.");
    }
}