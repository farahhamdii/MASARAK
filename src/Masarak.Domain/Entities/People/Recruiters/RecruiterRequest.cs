using Masarak.Domain.Entities.Recruiters.People;

namespace Masarak.Domain.Entities.Recruiters;

public class RecruiterRequest
{
    public Guid Id { get; set; }
    public Guid RecruiterId { get; set; }
    public Recruiter Recruiter { get; set; } = null!;
    public RequestStatus Status { get; set; } = RequestStatus.Pending;
    public string? RejectionReason { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? ReviewedAt { get; set; }
    public Guid? ReviewedByUserId { get; set; }
}