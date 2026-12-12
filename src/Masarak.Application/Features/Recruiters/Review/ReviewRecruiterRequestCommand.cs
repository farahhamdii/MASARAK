using Masarak.Application.Models.Common;
using MediatR;

namespace Masarak.Application.Features.Recruiters.Review;

public record ReviewRecruiterRequestCommand(
    Guid RequestId, Guid AdminUserId, bool Approve, string? RejectionReason)
    : IRequest<OperationResult>;