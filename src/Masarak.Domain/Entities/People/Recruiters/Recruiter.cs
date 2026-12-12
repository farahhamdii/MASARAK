namespace Masarak.Domain.Entities.Recruiters.People;

public class Recruiter
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }          
    public Guid CompanyId { get; set; }
    public Company Company { get; set; } = null!;
    public string JobTitle { get; set; } = string.Empty;
}
