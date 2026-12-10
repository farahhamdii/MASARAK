using Masarak.Application.Interfaces;
using MediatR;

namespace Masarak.Application.Features.Recruiters.CompanyProfile;

public class GetMyCompanyHandler : IRequestHandler<GetMyCompanyQuery, CompanyDto?>
{
    private readonly IRecruiterRepository _recruiters;
    public GetMyCompanyHandler(IRecruiterRepository recruiters) => _recruiters = recruiters;

    public async Task<CompanyDto?> Handle(GetMyCompanyQuery query, CancellationToken ct)
    {
        var c = await _recruiters.GetCompanyByUserIdAsync(query.UserId, ct);
        return c is null ? null
            : new CompanyDto(c.Id, c.Name, c.TaxId, c.Industry, c.Address, c.Website, c.Description);
    }
}