namespace Masarak.Application.Models.Recruiters;

public class RegisterRecruiterResult
{
    public bool Succeeded { get; set; }
    public string? UserId { get; set; }
    public Guid? RequestId { get; set; }
    public List<string> Errors { get; set; } = new();
}