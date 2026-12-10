using FluentValidation;

namespace Masarak.Application.Features.Recruiters.CompanyProfile;

public class UpdateMyCompanyValidator : AbstractValidator<UpdateMyCompanyCommand>
{
    public UpdateMyCompanyValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Website)
            .Must(u => Uri.TryCreate(u, UriKind.Absolute, out _))
            .When(x => !string.IsNullOrWhiteSpace(x.Website));
    }
}