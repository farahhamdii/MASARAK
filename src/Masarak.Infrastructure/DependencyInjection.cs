using Masarak.Application.Interfaces;
using Masarak.Infrastructure.Email;
using Masarak.Infrastructure.Identity;
using Masarak.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Masarak.Infrastructure.Caching;
using Masarak.Infrastructure.Otp;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Masarak.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection")));

        services.AddIdentityCore<ApplicationUser>()
            .AddRoles<IdentityRole<Guid>>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

        services.Configure<IdentityOptions>(options =>
        {
            options.User.RequireUniqueEmail = true;
        });

        services.AddScoped<IIdentityService, IdentityService>();

        services.AddScoped<ITokenService, JwtTokenService>();

        services.AddScoped<IRecruiterRepository, RecruiterRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped<IOtpService, OtpService>();

        services.AddSingleton<IGoogleTokenValidator, GoogleTokenValidator>();

        // Fallbacks until BE4 (Redis ICacheService) and the real IEmailService are registered.
        // TryAdd = skipped automatically if they were registered before AddInfrastructure.
        services.AddMemoryCache();
        services.TryAddSingleton<ICacheService, MemoryCacheService>();
        if (!string.IsNullOrWhiteSpace(configuration["Email:Smtp:Host"]))
            services.AddScoped<IEmailService, SmtpEmailService>();
        else
            services.TryAddScoped<IEmailService, LoggingEmailService>();

        return services;
    }
}