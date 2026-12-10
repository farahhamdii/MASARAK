using Masarak.Application.Interfaces;
using MediatR;

namespace Masarak.Application.Features.Recruiters.Status;

public class GetMyRequestStatusHandler
    : IRequestHandler<GetMyRequestStatusQuery, RecruiterStatusResult?>
{
    private readonly IRecruiterRepository _recruiters;
    public GetMyRequestStatusHandler(IRecruiterRepository recruiters) => _recruiters = recruiters;

    public async Task<RecruiterStatusResult?> Handle(
        GetMyRequestStatusQuery query, CancellationToken ct)
    {
        var request = await _recruiters.GetRequestByUserIdAsync(query.UserId, ct);
        if (request is null) return null;

        return new RecruiterStatusResult(
            request.Status.ToString(),
            request.RejectionReason,
            request.Recruiter.Company.Name,
            request.CreatedAt,
            request.ReviewedAt);
    }
}