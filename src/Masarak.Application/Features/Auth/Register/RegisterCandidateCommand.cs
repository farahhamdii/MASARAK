using Masarak.Application.Models.Auth;
using MediatR;

namespace Masarak.Application.Features.Auth.Register;

public record RegisterCandidateCommand(string FullName,string Email,string Password) : IRequest<RegisterCandidateResult>;