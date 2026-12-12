using Masarak.Application.Models.Auth;
using MediatR;

namespace Masarak.Application.Features.Auth.GoogleLogin;

public record GoogleLoginCommand(string IdToken) : IRequest<LoginResult>;
