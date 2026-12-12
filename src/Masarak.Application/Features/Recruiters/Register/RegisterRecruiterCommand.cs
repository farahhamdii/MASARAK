using Masarak.Application.Models.Recruiters;
using MediatR;

namespace Masarak.Application.Features.Recruiters.Register;

public record RegisterRecruiterCommand(
    string FullName,
    string Email,
    string Password,
    string JobTitle,
    string CompanyName,
    string TaxId,
    string? Industry,
    string? Address,
    string? Website,
    string? Description) : IRequest<RegisterRecruiterResult>;