using Masarak.Application.Interfaces;
using Masarak.Application.Models.Common;
using Masarak.Domain.Entities.Recruiters;
using Masarak.Domain.Entities.Recruiters.People;
using MediatR;

namespace Masarak.Application.Features.Recruiters.Review;

public class ReviewRecruiterRequestHandler
    : IRequestHandler<ReviewRecruiterRequestCommand, OperationResult>
{
    private readonly IRecruiterRepository _recruiters;
    private readonly IIdentityService _identity;
    private readonly IEmailService _email;

    public ReviewRecruiterRequestHandler(
        IRecruiterRepository recruiters, IIdentityService identity, IEmailService email)
    {
        _recruiters = recruiters;
        _identity = identity;
        _email = email;
    }

    public async Task<OperationResult> Handle(
        ReviewRecruiterRequestCommand cmd, CancellationToken ct)
    {
        var request = await _recruiters.GetRequestByIdAsync(cmd.RequestId, ct);
        if (request is null) return OperationResult.Fail("Request not found.");
        if (request.Status != RequestStatus.Pending)
            return OperationResult.Fail("This request has already been reviewed.");
        if (!cmd.Approve && string.IsNullOrWhiteSpace(cmd.RejectionReason))
            return OperationResult.Fail("Rejection reason is required.");

        request.Status = cmd.Approve ? RequestStatus.Approved : RequestStatus.Rejected;
        request.RejectionReason = cmd.Approve ? null : cmd.RejectionReason!.Trim();
        request.ReviewedAt = DateTimeOffset.UtcNow;
        request.ReviewedByUserId = cmd.AdminUserId;
        await _recruiters.SaveChangesAsync(ct);

        // الإيميل بعد ما القرار اتحفظ
        var to = await _identity.GetEmailByUserIdAsync(request.Recruiter.UserId, ct);
        if (to is not null)
        {
            var company = request.Recruiter.Company.Name;
            var subject = cmd.Approve
                ? "Your Masarak recruiter account was approved"
                : "Your Masarak recruiter request was declined";

            var body = cmd.Approve
                ? $"<p>Good news! Your request for <b>{company}</b> has been approved. You can now use your recruiter account.</p>"
                : $"<p>Your request for <b>{company}</b> was declined.</p><p>Reason: {System.Net.WebUtility.HtmlEncode(request.RejectionReason)}</p>";

            try
            {
                await _email.SendAsync(to, subject, body, ct);
            }
            catch (Exception)
            {
                // The decision is already saved; the email service logs the failure.
            }
        }

        return OperationResult.Ok();
    }
}