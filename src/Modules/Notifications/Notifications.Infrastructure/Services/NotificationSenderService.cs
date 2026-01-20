using MediatR;
using Microsoft.Extensions.Logging;
using Notifications.Application.Commands.MarkNotificationSent;
using Notifications.Domain.Entities;
using Notifications.Domain.Enums;
using Notifications.Infrastructure.Interfaces;

namespace Notifications.Infrastructure.Services;

/// <summary>
/// Service that sends notifications (email and in-app)
/// </summary>
public class NotificationSenderService
{
    private readonly IEmailSender _emailSender;
    private readonly IMediator _mediator;
    private readonly ILogger<NotificationSenderService> _logger;

    public NotificationSenderService(
        IEmailSender emailSender,
        IMediator mediator,
        ILogger<NotificationSenderService> logger)
    {
        _emailSender = emailSender;
        _mediator = mediator;
        _logger = logger;
    }

    public async Task<bool> SendNotificationAsync(Notification notification, CancellationToken cancellationToken = default)
    {
        try
        {
            if (notification.Type == NotificationType.Email)
            {
                if (string.IsNullOrEmpty(notification.EmailAddress))
                {
                    _logger.LogWarning("Email address is missing for notification {NotificationId}", notification.Id);
                    return false;
                }

                var success = await _emailSender.SendEmailAsync(
                    notification.EmailAddress,
                    notification.Title,
                    notification.Message,
                    isHtml: true,
                    cancellationToken);

                if (success)
                {
                    // Mark as sent via command
                    await _mediator.Send(new MarkNotificationSentCommand
                    {
                        NotificationId = notification.Id
                    }, cancellationToken);

                    return true;
                }
                else
                {
                    // Mark as failed
                    notification.MarkAsFailed("Email sending failed");
                    return false;
                }
            }
            else if (notification.Type == NotificationType.InApp)
            {
                // In-app notifications are automatically "sent" when created
                // Just mark as sent
                await _mediator.Send(new MarkNotificationSentCommand
                {
                    NotificationId = notification.Id
                }, cancellationToken);

                return true;
            }

            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending notification {NotificationId}", notification.Id);
            notification.MarkAsFailed($"Error sending notification: {ex.Message}");
            return false;
        }
    }
}


