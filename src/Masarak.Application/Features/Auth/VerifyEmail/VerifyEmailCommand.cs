using Masarak.Application.Models.Auth;
using MediatR;

namespace Masarak.Application.Features.Auth.VerifyEmail;

public record VerifyEmailCommand(string Email, string Code) : IRequest<AuthActionResult>;
