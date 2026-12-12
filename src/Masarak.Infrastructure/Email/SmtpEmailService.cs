﻿using Masarak.Application.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Net.Mail;

namespace Masarak.Infrastructure.Email;

public class SmtpEmailService : IEmailService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<SmtpEmailService> _logger;

    public SmtpEmailService(
        IConfiguration configuration,
        ILogger<SmtpEmailService> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task SendAsync(
        string to,
        string subject,
        string htmlBody,
        CancellationToken cancellationToken)
    {
        var host = _configuration["Email:Smtp:Host"]!;
        var port = int.Parse(_configuration["Email:Smtp:Port"] ?? "587");
        var username = _configuration["Email:Smtp:Username"]!;
        var password = _configuration["Email:Smtp:Password"]!;
        var fromName = _configuration["Email:Smtp:FromName"] ?? "Masarak";

        try
        {
            using var message = new MailMessage
            {
                From = new MailAddress(username, fromName),
                Subject = subject,
                Body = htmlBody,
                IsBodyHtml = true
            };

            message.To.Add(to);

            using var client = new SmtpClient(host, port)
            {
                EnableSsl = true,
                Credentials = new NetworkCredential(username, password)
            };

            await client.SendMailAsync(message, cancellationToken);
        }
        catch (Exception ex)
        {
            // IdentityService swallows send failures on purpose, so this log
            // is the only place you'll see them.
            _logger.LogError(ex, "Failed to send email to {To}", to);
            throw;
        }
    }
}