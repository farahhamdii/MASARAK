using MediatR;

namespace Masarak.Application.Features.Recruiters.CompanyProfile;

public record CompanyDto(
    Guid Id, string Name, string TaxId,
    string? Industry, string? Address, string? Website, string? Description);

public record GetMyCompanyQuery(Guid UserId) : IRequest<CompanyDto?>;