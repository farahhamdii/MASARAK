namespace Masarak.Application.Models.Common;

public class OperationResult
{
    public bool Succeeded { get; init; }
    public List<string> Errors { get; init; } = new();

    public static OperationResult Ok() => new() { Succeeded = true };
    public static OperationResult Fail(params string[] errors) =>
        new() { Succeeded = false, Errors = errors.ToList() };
}