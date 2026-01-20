namespace Notifications.Infrastructure.Interfaces;

/// <summary>
/// Email sender abstraction
/// </summary>
public interface IEmailSender
{
    /// <summary>
    /// Send an email
    /// </summary>
    Task<bool> SendEmailAsync(
        string to,
        string subject,
        string body,
        bool isHtml = true,
        CancellationToken cancellationToken = default);
}


