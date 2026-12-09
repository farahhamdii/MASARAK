using Masarak.Application.Models.Auth;
using MediatR;

namespace Masarak.Application.Features.Auth.Refresh;

public record RefreshTokenCommand(string RefreshToken): IRequest<LoginResult>;