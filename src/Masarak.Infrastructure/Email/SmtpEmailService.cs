using System.Net;
using System.Net.Mail;
using Masarak.Application.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Masarak.Infrastructure.Email;

public class SmtpEmailService : IEmailService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<SmtpEmailService> _logger;

    public SmtpEmailService(IConfiguration configuration, ILogger<SmtpEmailService> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task SendAsync(string to, string subject, string htmlBody, CancellationToken ct)
    {
        try
        {
            var host = _configuration["EmailSettings:Host"]
                ?? throw new InvalidOperationException("EmailSettings:Host is missing.");
            var port = int.Parse(_configuration["EmailSettings:Port"] ?? "587");
            var username = _configuration["EmailSettings:Username"];
            var password = _configuration["EmailSettings:Password"];
            var from = _configuration["EmailSettings:From"] ?? username
                ?? throw new InvalidOperationException("EmailSettings:From is missing.");

            using var message = new MailMessage(from, to, subject, htmlBody) { IsBodyHtml = true };
            using var client = new SmtpClient(host, port)
            {
                EnableSsl = true,
                Credentials = new NetworkCredential(username, password)
            };

            await client.SendMailAsync(message, ct);
        }
        catch (Exception ex)
        {
            // فشل الإيميل ما يبوظش قرار الأدمن
            _logger.LogError(ex, "Failed to send email to {To}", to);
        }
    }
}