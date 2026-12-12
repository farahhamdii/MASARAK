using Masarak.Application.Models.Auth;
using MediatR;

namespace Masarak.Application.Features.Auth.ResendOtp;

public record ResendOtpCommand(string Email) : IRequest<AuthActionResult>;
