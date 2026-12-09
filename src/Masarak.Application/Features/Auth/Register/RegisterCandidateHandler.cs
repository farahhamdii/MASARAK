using Masarak.Application.Interfaces;
using Masarak.Application.Models.Auth;
using MediatR;

namespace Masarak.Application.Features.Auth.Register;

public class RegisterCandidateHandler: IRequestHandler<RegisterCandidateCommand, RegisterCandidateResult>
{
    private readonly IIdentityService _identityService;

    public RegisterCandidateHandler(IIdentityService identityService)
    {
        _identityService = identityService;
    }

    public async Task<RegisterCandidateResult> Handle( RegisterCandidateCommand request, CancellationToken cancellationToken)
    {
        return await _identityService.RegisterCandidateAsync(
            request.FullName,
            request.Email,
            request.Password,
            cancellationToken);
    }
}