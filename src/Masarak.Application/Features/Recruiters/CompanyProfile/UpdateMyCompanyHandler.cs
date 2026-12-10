using Masarak.Application.Interfaces;
using Masarak.Application.Models.Common;
using MediatR;

namespace Masarak.Application.Features.Recruiters.CompanyProfile;

public class UpdateMyCompanyHandler : IRequestHandler<UpdateMyCompanyCommand, OperationResult>
{
    private readonly IRecruiterRepository _recruiters;
    public UpdateMyCompanyHandler(IRecruiterRepository recruiters) => _recruiters = recruiters;

    public async Task<OperationResult> Handle(UpdateMyCompanyCommand cmd, CancellationToken ct)
    {
        var company = await _recruiters.GetCompanyByUserIdAsync(cmd.UserId, ct);
        if (company is null) return OperationResult.Fail("Company not found.");

        company.Name = cmd.Name.Trim();
        company.Industry = cmd.Industry;
        company.Address = cmd.Address;
        company.Website = cmd.Website;
        company.Description = cmd.Description;
        company.UpdatedAt = DateTimeOffset.UtcNow;
        // TaxId عمداً مش بيتعدل

        await _recruiters.SaveChangesAsync(ct);
        return OperationResult.Ok();
    }
}