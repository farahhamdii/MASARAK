using FluentValidation;
using Masarak.Application.Features.Auth.Register;
using Masarak.Application.Features.Auth.Login;
using Masarak.Application.Features.Auth.Refresh;
using Masarak.Application.Features.Auth.Logout;
using Masarak.Application.Features.Auth.VerifyEmail;
using Masarak.Application.Features.Auth.ResendOtp;
using Masarak.Application.Features.Auth.ForgotPassword;
using Masarak.Application.Features.Auth.ResetPassword;
using Masarak.Application.Features.Auth.GoogleLogin;
using Masarak.Application.Features.Auth.GetCurrentUser;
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
            Message = "Candidate registered successfully. Please verify your email with the code we sent.",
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

    [HttpPost("verify-email")]
    [AllowAnonymous]
    public async Task<IActionResult> VerifyEmail(
        VerifyEmailCommand command,
        [FromServices] IValidator<VerifyEmailCommand> validator,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(command, cancellationToken);

        if (!validation.IsValid)
            return BadRequest(validation.Errors.Select(e => e.ErrorMessage));

        var result = await _sender.Send(command, cancellationToken);

        if (!result.Succeeded)
            return BadRequest(result.Errors);

        return Ok(new { Message = "Email verified successfully." });
    }

    [HttpPost("resend-otp")]
    [AllowAnonymous]
    public async Task<IActionResult> ResendOtp(
        ResendOtpCommand command,
        [FromServices] IValidator<ResendOtpCommand> validator,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(command, cancellationToken);

        if (!validation.IsValid)
            return BadRequest(validation.Errors.Select(e => e.ErrorMessage));

        await _sender.Send(command, cancellationToken);

        // Same response whether or not the email exists.
        return Ok(new
        {
            Message = "If the email is registered and not verified, a new code has been sent."
        });
    }

    [HttpPost("forgot-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ForgotPassword(
        ForgotPasswordCommand command,
        [FromServices] IValidator<ForgotPasswordCommand> validator,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(command, cancellationToken);

        if (!validation.IsValid)
            return BadRequest(validation.Errors.Select(e => e.ErrorMessage));

        await _sender.Send(command, cancellationToken);

        return Ok(new
        {
            Message = "If the email is registered, a reset code has been sent."
        });
    }

    [HttpPost("reset-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ResetPassword(
        ResetPasswordCommand command,
        [FromServices] IValidator<ResetPasswordCommand> validator,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(command, cancellationToken);

        if (!validation.IsValid)
            return BadRequest(validation.Errors.Select(e => e.ErrorMessage));

        var result = await _sender.Send(command, cancellationToken);

        if (!result.Succeeded)
            return BadRequest(result.Errors);

        return Ok(new { Message = "Password has been reset successfully." });
    }

    [HttpPost("google")]
    [AllowAnonymous]
    public async Task<IActionResult> GoogleLogin(
        GoogleLoginCommand command,
        [FromServices] IValidator<GoogleLoginCommand> validator,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(command, cancellationToken);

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

    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> Me(CancellationToken cancellationToken)
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userIdValue, out var userId))
            return Unauthorized();

        var result = await _sender.Send(
            new GetCurrentUserQuery(userId),
            cancellationToken);

        if (!result.Succeeded)
            return Unauthorized(result.Errors);

        return Ok(new
        {
            UserId = result.UserId,
            FullName = result.FullName,
            Email = result.Email,
            EmailConfirmed = result.EmailConfirmed,
            Roles = result.Roles,
            CreatedAt = result.CreatedAt
        });
    }
}
