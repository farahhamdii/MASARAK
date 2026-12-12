using Masarak.Application.Models.Auth;
using MediatR;

namespace Masarak.Application.Features.Auth.ForgotPassword;

public record ForgotPasswordCommand(string Email) : IRequest<AuthActionResult>;
