using Masarak.Application.Interfaces;
using Masarak.Application.Models.Auth;
using MediatR;

namespace Masarak.Application.Features.Auth.GetCurrentUser;

public class GetCurrentUserHandler : IRequestHandler<GetCurrentUserQuery, CurrentUserResult>
{
    private readonly IIdentityService _identityService;

    public GetCurrentUserHandler(IIdentityService identityService)
    {
        _identityService = identityService;
    }

    public async Task<CurrentUserResult> Handle(
        GetCurrentUserQuery request,
        CancellationToken cancellationToken)
    {
        return await _identityService.GetCurrentUserAsync(
            request.UserId,
            cancellationToken);
    }
}
