using Masarak.Application.Models.Auth;
using MediatR;

namespace Masarak.Application.Features.Auth.ResetPassword;

public record ResetPasswordCommand(
    string Email,
    string Code,
    string NewPassword) : IRequest<AuthActionResult>;
