using Masarak.Application.Models.Auth;
using MediatR;

namespace Masarak.Application.Features.Auth.Login;

public record LoginCommand(string Email,string Password) : IRequest<LoginResult>;