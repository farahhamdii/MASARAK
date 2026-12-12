using FluentValidation;
using Masarak.Application.Features.Auth.ForgotPassword;
using Masarak.Application.Features.Auth.GoogleLogin;
using Masarak.Application.Features.Auth.Login;
using Masarak.Application.Features.Auth.Register;
using Masarak.Application.Features.Auth.ResendOtp;
using Masarak.Application.Features.Auth.ResetPassword;
using Masarak.Application.Features.Auth.VerifyEmail;
using Masarak.Infrastructure;
using Masarak.Infrastructure.Identity;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddAuthorization();

builder.Services.AddEndpointsApiExplorer();

// Swagger + JWT Authorize
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT Access Token"
    });

    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] =
                new List<string>()
        });
});

builder.Services.AddInfrastructure(builder.Configuration);

// MediatR
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(
        typeof(RegisterCandidateCommand).Assembly));

// Validators
//builder.Services.AddScoped<IValidator<RegisterCandidateCommand>, RegisterCandidateValidator>();

//builder.Services.AddScoped<IValidator<LoginCommand>,LoginValidator>();

builder.Services.AddValidatorsFromAssemblyContaining<RegisterCandidateValidator>();

builder.Services.AddScoped<
    IValidator<VerifyEmailCommand>,
    VerifyEmailValidator>();

builder.Services.AddScoped<
    IValidator<ResendOtpCommand>,
    ResendOtpValidator>();

builder.Services.AddScoped<
    IValidator<ForgotPasswordCommand>,
    ForgotPasswordValidator>();

builder.Services.AddScoped<
    IValidator<ResetPasswordCommand>,
    ResetPasswordValidator>();

builder.Services.AddScoped<
    IValidator<GoogleLoginCommand>,
    GoogleLoginValidator>();

// JWT Authentication
var secretKey = builder.Configuration["JwtSettings:SecretKey"]
    ?? throw new InvalidOperationException("JWT SecretKey is missing.");

var issuer = builder.Configuration["JwtSettings:Issuer"];
var audience = builder.Configuration["JwtSettings:Audience"];

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme =
        JwtBearerDefaults.AuthenticationScheme;

    options.DefaultChallengeScheme =
        JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,

        ValidIssuer = issuer,
        ValidAudience = audience,

        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(secretKey)),

        ClockSkew = TimeSpan.Zero
    };
});

var app = builder.Build();

// Seed Roles
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider
        .GetRequiredService<RoleManager<IdentityRole<Guid>>>();

    await IdentitySeeder.SeedRolesAsync(roleManager);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
