using Masarak.Application.Interfaces;
using System.Net;

namespace Masarak.Infrastructure.Email;

public static class OtpEmailTemplate
{
    public static (string Subject, string Body) Build(
        OtpPurpose purpose,
        string fullName,
        string code)
    {
        var (subject, heading, message, footer) = purpose switch
        {
            OtpPurpose.EmailVerification => (
                "Your Masarak Verification Code",
                "Welcome to Masarak!",
                "Your email verification code is:",
                "If you did not create this account, please ignore this email."),

            _ => (
                "Your Masarak Password Reset Code",
                "Reset your password",
                "Your password reset code is:",
                "If you did not request a password reset, please ignore this email.")
        };

        var name = WebUtility.HtmlEncode(fullName);

        var body = $"""
            <div style="font-family:Arial,Helvetica,sans-serif;max-width:520px;margin:0 auto;padding:24px;color:#222;">
              <h2 style="margin:0 0 20px 0;">{heading}</h2>
              <p>Hello {name},</p>
              <p>{message}</p>
              <p style="font-size:34px;font-weight:bold;letter-spacing:10px;color:#4a6cf7;margin:24px 0;">{code}</p>
              <p>This code expires in 5 minutes.</p>
              <p>{footer}</p>
              <hr style="border:none;border-top:1px solid #ddd;margin:28px 0 12px 0;">
              <p style="font-size:12px;color:#888;">Masarak</p>
            </div>
            """;

        return (subject, body);
    }
}