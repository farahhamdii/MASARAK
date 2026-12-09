namespace Masarak.Application.Models.Auth;

public class LoginResult
{
    public bool Succeeded { get; set; }

    public string? UserId { get; set; }

    public string? Email { get; set; }

    public string? AccessToken { get; set; }

    public DateTime? ExpiresAt { get; set; }

    public List<string> Roles { get; set; } = new();

    public List<string> Errors { get; set; } = new();
    public string? RefreshToken { get; set; }

    public DateTimeOffset? RefreshTokenExpiresAt { get; set; }
}