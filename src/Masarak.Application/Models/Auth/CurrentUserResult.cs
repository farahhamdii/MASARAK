namespace Masarak.Application.Models.Auth;

public class CurrentUserResult
{
    public bool Succeeded { get; set; }

    public string? UserId { get; set; }

    public string? FullName { get; set; }

    public string? Email { get; set; }

    public bool EmailConfirmed { get; set; }

    public List<string> Roles { get; set; } = new();

    public DateTimeOffset? CreatedAt { get; set; }

    public List<string> Errors { get; set; } = new();
}
