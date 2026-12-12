using Masarak.Application.Models.Auth;
using MediatR;

namespace Masarak.Application.Features.Auth.GetCurrentUser;

public record GetCurrentUserQuery(Guid UserId) : IRequest<CurrentUserResult>;
