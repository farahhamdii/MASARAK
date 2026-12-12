namespace Masarak.Application.Models.Auth;

public record OtpGenerateResult(bool Succeeded, string? Code, string? Error);

public record OtpVerifyResult(bool Succeeded, string? Error);
