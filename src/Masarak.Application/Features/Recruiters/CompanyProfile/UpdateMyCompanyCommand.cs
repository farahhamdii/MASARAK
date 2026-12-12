using Masarak.Application.Models.Common;
using MediatR;

namespace Masarak.Application.Features.Recruiters.CompanyProfile;

public record UpdateMyCompanyCommand(
    Guid UserId, string Name,
    string? Industry, string? Address, string? Website, string? Description)
    : IRequest<OperationResult>;