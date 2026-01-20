using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MimeKit;
using Notifications.Infrastructure.Interfaces;

namespace Notifications.Infrastructure.Services;

/// <summary>
/// SMTP email sender implementation using MailKit
/// </summary>
public class SmtpEmailSender : IEmailSender
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<SmtpEmailSender> _logger;
    private readonly string _smtpHost;
    private readonly int _smtpPort;
    private readonly string _smtpUsername;
    private readonly string _smtpPassword;
    private readonly string _fromEmail;
    private readonly string _fromName;

    public SmtpEmailSender(
        IConfiguration configuration,
        ILogger<SmtpEmailSender> logger)
    {
        _configuration = configuration;
        _logger = logger;

        _smtpHost = _configuration["Email:Smtp:Host"] ??
                    Environment.GetEnvironmentVariable("SMTP_HOST") ??
                    throw new InvalidOperationException("SMTP Host not configured.");

        _smtpPort = int.Parse(_configuration["Email:Smtp:Port"] ??
                             Environment.GetEnvironmentVariable("SMTP_PORT") ??
                             "587");

        _smtpUsername = _configuration["Email:Smtp:Username"] ??
                       Environment.GetEnvironmentVariable("SMTP_USERNAME") ??
                       throw new InvalidOperationException("SMTP Username not configured.");

        _smtpPassword = _configuration["Email:Smtp:Password"] ??
                       Environment.GetEnvironmentVariable("SMTP_PASSWORD") ??
                       throw new InvalidOperationException("SMTP Password not configured.");

        _fromEmail = _configuration["Email:From:Address"] ??
                    Environment.GetEnvironmentVariable("EMAIL_FROM_ADDRESS") ??
                    throw new InvalidOperationException("Email From Address not configured.");

        _fromName = _configuration["Email:From:Name"] ??
                   Environment.GetEnvironmentVariable("EMAIL_FROM_NAME") ??
                   "Event Ticketing Platform";
    }

    public async Task<bool> SendEmailAsync(
        string to,
        string subject,
        string body,
        bool isHtml = true,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(_fromName, _fromEmail));
            message.To.Add(new MailboxAddress("", to));
            message.Subject = subject;

            var bodyBuilder = new BodyBuilder();
            if (isHtml)
            {
                bodyBuilder.HtmlBody = body;
            }
            else
            {
                bodyBuilder.TextBody = body;
            }

            message.Body = bodyBuilder.ToMessageBody();

            using var client = new SmtpClient();
            await client.ConnectAsync(_smtpHost, _smtpPort, SecureSocketOptions.StartTls, cancellationToken);
            await client.AuthenticateAsync(_smtpUsername, _smtpPassword, cancellationToken);
            await client.SendAsync(message, cancellationToken);
            await client.DisconnectAsync(true, cancellationToken);

            _logger.LogInformation("Email sent successfully to {To}", to);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending email to {To}", to);
            return false;
        }
    }
}


