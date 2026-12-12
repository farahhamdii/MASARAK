using FluentValidation;
using Masarak.Application.Features.Recruiters.CompanyProfile;
using Masarak.Application.Features.Recruiters.Register;
using Masarak.Application.Features.Recruiters.Status;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Masarak.API.Controllers;

[ApiController]
[Route("api/recruiters")]
public class RecruitersController : ControllerBase
{
    private readonly ISender _sender;
    private readonly IValidator<RegisterRecruiterCommand> _registerValidator;
    private readonly IValidator<UpdateMyCompanyCommand> _updateCompanyValidator;

    public RecruitersController(
        ISender sender,
        IValidator<RegisterRecruiterCommand> registerValidator,
        IValidator<UpdateMyCompanyCommand> updateCompanyValidator)
    {
        _sender = sender;
        _registerValidator = registerValidator;
        _updateCompanyValidator = updateCompanyValidator;
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register(RegisterRecruiterCommand command, CancellationToken ct)
    {
        var validation = await _registerValidator.ValidateAsync(command, ct);
        if (!validation.IsValid)
            return BadRequest(validation.Errors.Select(e => e.ErrorMessage));

        var result = await _sender.Send(command, ct);
        if (!result.Succeeded) return BadRequest(result.Errors);

        return Ok(new
        {
            Message = "Registration received. Your request is pending review.",
            result.UserId,
            result.RequestId,
            Status = "Pending"
        });
    }

    [HttpGet("status")]
    [Authorize(Roles = "RECRUITER")]
    public async Task<IActionResult> GetStatus(CancellationToken ct)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();

        var result = await _sender.Send(new GetMyRequestStatusQuery(userId), ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpGet("company")]
    [Authorize(Roles = "RECRUITER")]
    public async Task<IActionResult> GetCompany(CancellationToken ct)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();

        var result = await _sender.Send(new GetMyCompanyQuery(userId), ct);
        return result is null ? NotFound() : Ok(result);
    }

    public record UpdateCompanyRequest(
        string Name, string? Industry, string? Address, string? Website, string? Description);

    [HttpPut("company")]
    [Authorize(Roles = "RECRUITER")]
    public async Task<IActionResult> UpdateCompany(UpdateCompanyRequest body, CancellationToken ct)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();

        var command = new UpdateMyCompanyCommand(
            userId, body.Name, body.Industry, body.Address, body.Website, body.Description);

        var validation = await _updateCompanyValidator.ValidateAsync(command, ct);
        if (!validation.IsValid)
            return BadRequest(validation.Errors.Select(e => e.ErrorMessage));

        var result = await _sender.Send(command, ct);
        return result.Succeeded ? Ok(new { Message = "Company updated." }) : BadRequest(result.Errors);
    }

    private bool TryGetUserId(out Guid userId) =>
        Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out userId);
}