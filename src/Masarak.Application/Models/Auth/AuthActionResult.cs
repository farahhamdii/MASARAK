namespace Masarak.Application.Models.Auth;

public class AuthActionResult
{
    public bool Succeeded { get; set; }

    public List<string> Errors { get; set; } = new();

    public static AuthActionResult Success() => new() { Succeeded = true };

    public static AuthActionResult Fail(params string[] errors) =>
        new() { Succeeded = false, Errors = errors.ToList() };
}
