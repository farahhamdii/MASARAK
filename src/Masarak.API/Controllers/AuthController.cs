using FluentValidation;
using Masarak.Application.Features.Auth.Register;
using Masarak.Application.Features.Auth.Login;
using Masarak.Application.Features.Auth.Refresh;
using Masarak.Application.Features.Auth.Logout;
using Masarak.Application.Models.Auth;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Masarak.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly ISender _sender;
    private readonly IValidator<RegisterCandidateCommand> _registerValidator;
    private readonly IValidator<LoginCommand> _loginValidator;

    public AuthController(
        ISender sender,
        IValidator<RegisterCandidateCommand> registerValidator,
        IValidator<LoginCommand> loginValidator)
    {
        _sender = sender;
        _registerValidator = registerValidator;
        _loginValidator = loginValidator;
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> RegisterCandidate(
        RegisterCandidateCommand command,
        CancellationToken cancellationToken)
    {
        var validation = await _registerValidator.ValidateAsync(
            command, cancellationToken);

        if (!validation.IsValid)
            return BadRequest(validation.Errors.Select(e => e.ErrorMessage));

        var result = await _sender.Send(command, cancellationToken);

        if (!result.Succeeded)
            return BadRequest(result.Errors);

        return Ok(new
        {
            Message = "Candidate registered successfully.",
            UserId = result.UserId
        });
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(
        LoginCommand command,
        CancellationToken cancellationToken)
    {
        var validation = await _loginValidator.ValidateAsync(
            command, cancellationToken);

        if (!validation.IsValid)
            return BadRequest(validation.Errors.Select(e => e.ErrorMessage));

        var result = await _sender.Send(command, cancellationToken);

        if (!result.Succeeded)
            return Unauthorized(result.Errors);

        return Ok(new
        {
            Message = "Login successful.",
            UserId = result.UserId,
            Email = result.Email,
            Roles = result.Roles,
            AccessToken = result.AccessToken,
            ExpiresAt = result.ExpiresAt,
            RefreshToken = result.RefreshToken,
            RefreshTokenExpiresAt = result.RefreshTokenExpiresAt
        });
    }

    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<IActionResult> Refresh(
        RefreshTokenRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
            return BadRequest("Refresh token is required.");

        var result = await _sender.Send(
            new RefreshTokenCommand(request.RefreshToken),
            cancellationToken);

        if (!result.Succeeded)
            return Unauthorized(result.Errors);

        return Ok(new
        {
            Message = "Token refreshed successfully.",
            AccessToken = result.AccessToken,
            ExpiresAt = result.ExpiresAt,
            RefreshToken = result.RefreshToken,
            RefreshTokenExpiresAt = result.RefreshTokenExpiresAt
        });
    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout(
        LogoutRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
            return BadRequest("Refresh token is required.");

        var userIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userIdValue, out var userId))
            return Unauthorized();

        var result = await _sender.Send(
            new LogoutCommand(request.RefreshToken, userId),
            cancellationToken);

        if (!result)
            return BadRequest("Invalid refresh token.");

        return Ok(new
        {
            Message = "Logged out successfully."
        });
    }
}

