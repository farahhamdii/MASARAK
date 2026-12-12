namespace Masarak.Application.Models.Auth;

public record GoogleUserInfo(
    string Subject,
    string Email,
    bool EmailVerified,
    string? Name);
