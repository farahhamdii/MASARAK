using MediatR;

namespace Masarak.Application.Features.Recruiters.Status;

public record RecruiterStatusResult(
    string Status,
    string? RejectionReason,
    string CompanyName,
    DateTimeOffset CreatedAt,
    DateTimeOffset? ReviewedAt);

public record GetMyRequestStatusQuery(Guid UserId) : IRequest<RecruiterStatusResult?>;