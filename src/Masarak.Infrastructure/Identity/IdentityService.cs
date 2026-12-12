using Masarak.Application.Interfaces;
using Masarak.Application.Models.Auth;
using Masarak.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Net;
using Masarak.Infrastructure.Email;

namespace Masarak.Infrastructure.Identity;

public class IdentityService : IIdentityService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole<Guid>> _roleManager;
    private readonly ITokenService _tokenService;
    private readonly ApplicationDbContext _context;
    private readonly IOtpService _otpService;
    private readonly IEmailService _emailService;

    private const string CandidateRole = "CANDIDATE";
    private const string GoogleProvider = "Google";

    public IdentityService(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole<Guid>> roleManager,
        ITokenService tokenService,
        ApplicationDbContext context,
        IOtpService otpService,
        IEmailService emailService
        )
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _tokenService = tokenService;
        _context = context;
        _otpService = otpService;
        _emailService = emailService;
    }

    // REGISTER
    //public async Task<RegisterCandidateResult> RegisterCandidateAsync(
    //    string fullName,
    //    string email,
    //    string password,
    //    CancellationToken cancellationToken)
    //{
    //    var existingUser = await _userManager.FindByEmailAsync(email);

    //    if (existingUser != null)
    //    {
    //        return new RegisterCandidateResult
    //        {
    //            Succeeded = false,
    //            Errors = new List<string>
    //            {
    //                "Email is already registered."
    //            }
    //        };
    //    }

    //    const string candidateRole = "CANDIDATE";

    //    if (!await _roleManager.RoleExistsAsync(candidateRole))
    //    {
    //        return new RegisterCandidateResult
    //        {
    //            Succeeded = false,
    //            Errors = new List<string>
    //            {
    //                "CANDIDATE role has not been seeded."
    //            }
    //        };
    //    }

    //    var user = new ApplicationUser
    //    {
    //        FullName = fullName,
    //        Email = email,
    //        UserName = email,
    //        IsActive = true,
    //        CreatedAt = DateTimeOffset.UtcNow,
    //        UpdatedAt = DateTimeOffset.UtcNow
    //    };

    //    var createResult = await _userManager.CreateAsync(user, password);

    //    if (!createResult.Succeeded)
    //    {
    //        return new RegisterCandidateResult
    //        {
    //            Succeeded = false,
    //            Errors = createResult.Errors
    //                .Select(e => e.Description)
    //                .ToList()
    //        };
    //    }

    //    var addRoleResult = await _userManager.AddToRoleAsync(
    //        user,
    //        candidateRole);

    //    if (!addRoleResult.Succeeded)
    //    {
    //        await _userManager.DeleteAsync(user);

    //        return new RegisterCandidateResult
    //        {
    //            Succeeded = false,
    //            Errors = addRoleResult.Errors
    //                .Select(e => e.Description)
    //                .ToList()
    //        };
    //    }

    //    return new RegisterCandidateResult
    //    {
    //        Succeeded = true,
    //        UserId = user.Id.ToString()
    //    };
    //}

    // LOGIN
    public async Task<LoginResult> LoginAsync(
        string email,
        string password,
        CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByEmailAsync(email);

        if (user == null || !user.IsActive)
        {
            return new LoginResult
            {
                Succeeded = false,
                Errors = new List<string>
                {
                    "Invalid email or password."
                }
            };
        }

        // Same message as a wrong password, so lockout doesn't reveal that the account exists.
        if (await _userManager.IsLockedOutAsync(user))
        {
            return FailedLogin("Invalid email or password.");
        }

        var passwordValid = await _userManager.CheckPasswordAsync(
            user,
            password);

        if (!passwordValid)
        {
            await _userManager.AccessFailedAsync(user);

            return new LoginResult
            {
                Succeeded = false,
                Errors = new List<string>
                {
                    "Invalid email or password."
                }
            };
        }

        await _userManager.ResetAccessFailedCountAsync(user);

        if (!user.EmailConfirmed)
        {
            return new LoginResult
            {
                Succeeded = false,
                Errors = new List<string>
                {
                    "Email is not verified. Please verify your email first."
                }
            };
        }

        var roles = await _userManager.GetRolesAsync(user);
        return await GenerateLoginTokensAsync(user, roles, cancellationToken);
    }
    private async Task<LoginResult> GenerateLoginTokensAsync(
    ApplicationUser user,
    IList<string> roles,
    CancellationToken cancellationToken)
    {
        var accessToken = _tokenService.GenerateAccessToken(
            user.Id,
            user.Email!,
            roles);

        var refreshToken = _tokenService.GenerateRefreshToken();

        var refreshTokenExpiry = DateTimeOffset.UtcNow.AddDays(7);

        var refreshTokenEntity = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            TokenHash = _tokenService.HashRefreshToken(refreshToken),
            CreatedAt = DateTimeOffset.UtcNow,
            ExpiresAt = refreshTokenExpiry
        };

        _context.RefreshTokens.Add(refreshTokenEntity);

        await _context.SaveChangesAsync(cancellationToken);
        return new LoginResult
        {
            Succeeded = true,
            UserId = user.Id.ToString(),
            Email = user.Email,
            Roles = roles.ToList(),
            AccessToken = accessToken.Token,
            ExpiresAt = accessToken.ExpiresAt,
            RefreshToken = refreshToken,
            RefreshTokenExpiresAt = refreshTokenExpiry
        };
    }
    public async Task<LoginResult> RefreshAsync(
    string refreshToken,
    CancellationToken cancellationToken)
    {
        var tokenHash = _tokenService.HashRefreshToken(refreshToken);

        var storedToken = await _context.RefreshTokens
        .FirstOrDefaultAsync(
         x => x.TokenHash == tokenHash,
         cancellationToken);

        if (storedToken == null ||
            storedToken.RevokedAt != null ||
            storedToken.ExpiresAt <= DateTimeOffset.UtcNow)
        {
            return new LoginResult
            {
                Succeeded = false,
                Errors = new List<string>
            {
                "Invalid or expired refresh token."
            }
            };
        }

        var user = await _userManager.FindByIdAsync(
            storedToken.UserId.ToString());

        if (user == null || !user.IsActive)
        {
            return new LoginResult
            {
                Succeeded = false,
                Errors = new List<string>
            {
                "User not found or inactive."
            }
            };
        }

        var roles = await _userManager.GetRolesAsync(user);

        var newRefreshToken = _tokenService.GenerateRefreshToken();

        var newRefreshTokenHash =
            _tokenService.HashRefreshToken(newRefreshToken);

        var refreshTokenExpiry = DateTimeOffset.UtcNow.AddDays(7);

        // Revoke old token
        storedToken.RevokedAt = DateTimeOffset.UtcNow;
        storedToken.ReplacedByTokenHash = newRefreshTokenHash;

        // Save new token
        _context.RefreshTokens.Add(new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            TokenHash = newRefreshTokenHash,
            CreatedAt = DateTimeOffset.UtcNow,
            ExpiresAt = refreshTokenExpiry
        });

        await _context.SaveChangesAsync(cancellationToken);

        var accessToken = _tokenService.GenerateAccessToken(
            user.Id,
            user.Email!,
            roles);

        return new LoginResult
        {
            Succeeded = true,
            UserId = user.Id.ToString(),
            Email = user.Email,
            Roles = roles.ToList(),
            AccessToken = accessToken.Token,
            ExpiresAt = accessToken.ExpiresAt,
            RefreshToken = newRefreshToken,
            RefreshTokenExpiresAt = refreshTokenExpiry
        };
    }
    public async Task<bool> LogoutAsync(
    string refreshToken,
    Guid userId,
    CancellationToken cancellationToken)
    {
        var tokenHash = _tokenService.HashRefreshToken(refreshToken);

        var storedToken = await _context.RefreshTokens
            .FirstOrDefaultAsync(
                x => x.TokenHash == tokenHash &&
                     x.UserId == userId,
                cancellationToken);

        if (storedToken == null || storedToken.RevokedAt != null)
        {
            return false;
        }

        storedToken.RevokedAt = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<RegisterCandidateResult> RegisterCandidateAsync(
        string fullName, string email, string password, CancellationToken cancellationToken)
    {
        var result = await RegisterUserAsync(
            fullName, email, password, CandidateRole, cancellationToken);

        if (result.Succeeded)
        {
            var user = await _userManager.FindByIdAsync(result.UserId!);

            // Best effort: if the email can't be sent now, the user can call resend-otp.
            await TrySendOtpAsync(user!, OtpPurpose.EmailVerification, cancellationToken);
        }

        return result;
    }

    public async Task<RegisterCandidateResult> RegisterUserAsync(
        string fullName, string email, string password, string role, CancellationToken cancellationToken)
    {
        var existingUser = await _userManager.FindByEmailAsync(email);
        if (existingUser != null)
            return new RegisterCandidateResult { Succeeded = false, Errors = new() { "Email is already registered." } };

        if (!await _roleManager.RoleExistsAsync(role))
            return new RegisterCandidateResult { Succeeded = false, Errors = new() { $"{role} role has not been seeded." } };

        var user = new ApplicationUser
        {
            FullName = fullName,
            Email = email,
            UserName = email,
            IsActive = true,
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow
        };

        var createResult = await _userManager.CreateAsync(user, password);
        if (!createResult.Succeeded)
            return new RegisterCandidateResult
            {
                Succeeded = false,
                Errors = createResult.Errors.Select(e => e.Description).ToList()
            };

        var addRoleResult = await _userManager.AddToRoleAsync(user, role);
        if (!addRoleResult.Succeeded)
        {
            await _userManager.DeleteAsync(user);
            return new RegisterCandidateResult
            {
                Succeeded = false,
                Errors = addRoleResult.Errors.Select(e => e.Description).ToList()
            };
        }

        return new RegisterCandidateResult { Succeeded = true, UserId = user.Id.ToString() };
    }

    public async Task<string?> GetEmailByUserIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        return user?.Email;
    }

    // VERIFY EMAIL
    public async Task<AuthActionResult> VerifyEmailAsync(
        string email,
        string code,
        CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByEmailAsync(email);

        if (user == null || !user.IsActive || user.EmailConfirmed)
            return AuthActionResult.Fail("Code is invalid or expired.");

        var otp = await _otpService.VerifyAsync(
            user.Email!,
            OtpPurpose.EmailVerification,
            code,
            cancellationToken);

        if (!otp.Succeeded)
            return AuthActionResult.Fail(otp.Error!);

        user.EmailConfirmed = true;
        user.UpdatedAt = DateTimeOffset.UtcNow;

        var update = await _userManager.UpdateAsync(user);

        if (!update.Succeeded)
            return AuthActionResult.Fail(
                update.Errors.Select(e => e.Description).ToArray());

        return AuthActionResult.Success();
    }

    // RESEND OTP
    public async Task<AuthActionResult> ResendOtpAsync(
        string email,
        CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByEmailAsync(email);

        // Always "success" so the endpoint can't be used to find registered emails.
        if (user != null && user.IsActive && !user.EmailConfirmed)
        {
            await TrySendOtpAsync(user, OtpPurpose.EmailVerification, cancellationToken);
        }

        return AuthActionResult.Success();
    }

    // FORGOT PASSWORD
    public async Task<AuthActionResult> ForgotPasswordAsync(
        string email,
        CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByEmailAsync(email);

        // Always "success" - same reason as ResendOtpAsync.
        if (user != null && user.IsActive)
        {
            await TrySendOtpAsync(user, OtpPurpose.PasswordReset, cancellationToken);
        }

        return AuthActionResult.Success();
    }

    // RESET PASSWORD
    public async Task<AuthActionResult> ResetPasswordAsync(
        string email,
        string code,
        string newPassword,
        CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByEmailAsync(email);

        if (user == null || !user.IsActive)
            return AuthActionResult.Fail("Code is invalid or expired.");

        // Validate the password BEFORE consuming the single-use OTP,
        // so a weak password doesn't burn the user's code.
        var passwordErrors = new List<string>();

        foreach (var validator in _userManager.PasswordValidators)
        {
            var validation = await validator.ValidateAsync(
                _userManager, user, newPassword);

            if (!validation.Succeeded)
                passwordErrors.AddRange(validation.Errors.Select(e => e.Description));
        }

        if (passwordErrors.Count > 0)
            return AuthActionResult.Fail(passwordErrors.ToArray());

        var otp = await _otpService.VerifyAsync(
            user.Email!,
            OtpPurpose.PasswordReset,
            code,
            cancellationToken);

        if (!otp.Succeeded)
            return AuthActionResult.Fail(otp.Error!);

        var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);

        var reset = await _userManager.ResetPasswordAsync(
            user, resetToken, newPassword);

        if (!reset.Succeeded)
            return AuthActionResult.Fail(
                reset.Errors.Select(e => e.Description).ToArray());

        // The code proved ownership of the email, and a new password lifts any lockout.
        user.EmailConfirmed = true;
        user.UpdatedAt = DateTimeOffset.UtcNow;
        await _userManager.UpdateAsync(user);
        await _userManager.SetLockoutEndDateAsync(user, null);
        await _userManager.ResetAccessFailedCountAsync(user);

        // Kill every existing session: old refresh tokens must not survive a password reset.
        var activeTokens = await _context.RefreshTokens
            .Where(x => x.UserId == user.Id && x.RevokedAt == null)
            .ToListAsync(cancellationToken);

        foreach (var token in activeTokens)
            token.RevokedAt = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return AuthActionResult.Success();
    }

    // GOOGLE LOGIN
    public async Task<LoginResult> LoginWithGoogleAsync(
        GoogleUserInfo googleUser,
        CancellationToken cancellationToken)
    {
        if (!googleUser.EmailVerified)
            return FailedLogin("Google email is not verified.");

        var user = await _userManager.FindByLoginAsync(
            GoogleProvider, googleUser.Subject);

        if (user == null)
        {
            user = await _userManager.FindByEmailAsync(googleUser.Email);

            if (user == null)
            {
                if (!await _roleManager.RoleExistsAsync(CandidateRole))
                    return FailedLogin("CANDIDATE role has not been seeded.");

                user = new ApplicationUser
                {
                    FullName = string.IsNullOrWhiteSpace(googleUser.Name)
                        ? googleUser.Email
                        : googleUser.Name,
                    Email = googleUser.Email,
                    UserName = googleUser.Email,
                    EmailConfirmed = true,
                    IsActive = true,
                    CreatedAt = DateTimeOffset.UtcNow,
                    UpdatedAt = DateTimeOffset.UtcNow
                };

                // No password: Google-only account (can still set one via forgot-password).
                var create = await _userManager.CreateAsync(user);

                if (!create.Succeeded)
                    return FailedLogin(create.Errors.Select(e => e.Description).ToArray());

                var addRole = await _userManager.AddToRoleAsync(user, CandidateRole);

                if (!addRole.Succeeded)
                {
                    await _userManager.DeleteAsync(user);
                    return FailedLogin(addRole.Errors.Select(e => e.Description).ToArray());
                }
            }
            else if (!user.EmailConfirmed)
            {
                // Pre-hijacking protection: someone may have registered this email with
                // THEIR password before the real owner showed up. Google proved ownership,
                // so drop that unverified password.
                if (await _userManager.HasPasswordAsync(user))
                    await _userManager.RemovePasswordAsync(user);

                user.EmailConfirmed = true;
                user.UpdatedAt = DateTimeOffset.UtcNow;
                await _userManager.UpdateAsync(user);
            }

            var addLogin = await _userManager.AddLoginAsync(
                user,
                new UserLoginInfo(GoogleProvider, googleUser.Subject, GoogleProvider));

            if (!addLogin.Succeeded)
                return FailedLogin(addLogin.Errors.Select(e => e.Description).ToArray());
        }

        if (!user.IsActive)
            return FailedLogin("User not found or inactive.");

        var roles = await _userManager.GetRolesAsync(user);

        return await GenerateLoginTokensAsync(user, roles, cancellationToken);
    }

    // ME
    public async Task<CurrentUserResult> GetCurrentUserAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());

        if (user == null || !user.IsActive)
        {
            return new CurrentUserResult
            {
                Succeeded = false,
                Errors = new List<string> { "User not found or inactive." }
            };
        }

        var roles = await _userManager.GetRolesAsync(user);

        return new CurrentUserResult
        {
            Succeeded = true,
            UserId = user.Id.ToString(),
            FullName = user.FullName,
            Email = user.Email,
            EmailConfirmed = user.EmailConfirmed,
            Roles = roles.ToList(),
            CreatedAt = user.CreatedAt
        };
    }

    // HELPERS
    private async Task<bool> TrySendOtpAsync(
        ApplicationUser user,
        OtpPurpose purpose,
        CancellationToken cancellationToken)
    {
        var otp = await _otpService.GenerateAsync(
            user.Email!, purpose, cancellationToken);

        // Cooldown hit -> a valid code was already sent less than 60s ago.
        if (!otp.Succeeded)
            return false;

        var (subject, body) = OtpEmailTemplate.Build(
           purpose, user.FullName, otp.Code!);

        try
        {
            await _emailService.SendAsync(
                user.Email!, subject, body, cancellationToken);

            return true;
        }
        catch
        {
            // Don't fail registration / leak account existence because the mail server hiccuped.
            return false;
        }
    }

    private static LoginResult FailedLogin(params string[] errors) =>
        new()
        {
            Succeeded = false,
            Errors = errors.ToList()
        };
}
