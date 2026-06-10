using IdentityService.Application.Interfaces;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MimeKit;

namespace IdentityService.Infrastructure.Email;

public class EmailService : IEmailService
{
    private readonly IConfiguration _config;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IConfiguration config, ILogger<EmailService> logger)
    {
        _config = config;
        _logger = logger;
    }

    public async Task SendOtpEmailAsync(string toEmail, string toName, string otpCode)
    {
        var smtpSettings = _config.GetSection("SmtpSettings");

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(
            smtpSettings["SenderName"] ?? "StayEasy",
            smtpSettings["SenderEmail"]!));
        message.To.Add(new MailboxAddress(toName, toEmail));
        message.Subject = "StayEasy - Your Email Verification OTP";

        message.Body = new TextPart("html")
        {
            Text = BuildEmailBody(toName, otpCode)
        };

        using var client = new SmtpClient();
        try
        {
            await client.ConnectAsync(
                smtpSettings["Host"]!,
                int.Parse(smtpSettings["Port"] ?? "587"),
                SecureSocketOptions.StartTls);

            await client.AuthenticateAsync(
                smtpSettings["Username"]!,
                smtpSettings["Password"]!);

            await client.SendAsync(message);
            await client.DisconnectAsync(true);

            _logger.LogInformation("OTP email sent to {Email}", toEmail);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send OTP email to {Email}", toEmail);
            throw new InvalidOperationException("Failed to send OTP email. Please try again.");
        }
    }

    private static string BuildEmailBody(string name, string otp) => $"""
        <!DOCTYPE html>
        <html>
        <body style="font-family: Arial, sans-serif; background:#f4f4f4; padding:20px;">
          <div style="max-width:500px; margin:auto; background:white;
                      border-radius:8px; padding:30px; box-shadow:0 2px 8px rgba(0,0,0,0.1);">
            <h2 style="color:#1a237e; text-align:center;">StayEasy</h2>
            <h3 style="color:#333;">Email Verification</h3>
            <p>Hi <strong>{name}</strong>,</p>
            <p>Thank you for registering with StayEasy. Use the OTP below to verify your email address.</p>
            <div style="text-align:center; margin:30px 0;">
              <span style="font-size:36px; font-weight:bold; letter-spacing:10px;
                           color:#1a237e; background:#e8eaf6; padding:15px 25px;
                           border-radius:8px;">{otp}</span>
            </div>
            <p style="color:#666;">This OTP is valid for <strong>10 minutes</strong>.</p>
            <p style="color:#666;">If you did not register, please ignore this email.</p>
            <hr style="border:none; border-top:1px solid #eee; margin:20px 0;">
            <p style="color:#999; font-size:12px; text-align:center;">
              &copy; 2024 StayEasy Hotel Booking System
            </p>
          </div>
        </body>
        </html>
        """;
}
