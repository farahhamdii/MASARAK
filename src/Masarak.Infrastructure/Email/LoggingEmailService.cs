using Masarak.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace Masarak.Infrastructure.Email;

/// <summary>
/// Dev fallback: writes the email to the log instead of sending it.
/// Replace with the real IEmailService (SMTP / SendGrid ...) - do NOT ship this to production,
/// the log contains the OTP.
/// </summary>
public class LoggingEmailService : IEmailService
{
    private readonly ILogger<LoggingEmailService> _logger;

    public LoggingEmailService(ILogger<LoggingEmailService> logger)
    {
        _logger = logger;
    }

    public Task SendAsync(
        string to,
        string subject,
        string htmlBody,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "EMAIL to {To} | {Subject} | {Body}",
            to, subject, htmlBody);

        return Task.CompletedTask;
    }
}
