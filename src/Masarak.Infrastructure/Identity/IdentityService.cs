using Masarak.Application.Interfaces;
using Masarak.Application.Models.Auth;
using Masarak.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Masarak.Infrastructure.Identity;

public class IdentityService : IIdentityService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole<Guid>> _roleManager;
    private readonly ITokenService _tokenService;
    private readonly ApplicationDbContext _context;

    public IdentityService(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole<Guid>> roleManager,
        ITokenService tokenService,
        ApplicationDbContext context
        )
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _tokenService = tokenService;
        _context = context;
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

        var passwordValid = await _userManager.CheckPasswordAsync(
            user,
            password);

        if (!passwordValid)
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

    public Task<RegisterCandidateResult> RegisterCandidateAsync(
    string fullName, string email, string password, CancellationToken cancellationToken)
    => RegisterUserAsync(fullName, email, password, "CANDIDATE", cancellationToken);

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
}