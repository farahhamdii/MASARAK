using MediatR;

namespace Masarak.Application.Features.Auth.Logout;

public record LogoutCommand(
    string RefreshToken,
    Guid UserId) : IRequest<bool>;