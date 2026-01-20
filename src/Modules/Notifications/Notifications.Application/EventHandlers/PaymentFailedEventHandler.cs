using MediatR;
using Microsoft.Extensions.Logging;
using Notifications.Application.Commands.CreateNotification;
using Notifications.Domain.Enums;
using Payments.Domain.DomainEvents;

namespace Notifications.Application.EventHandlers;

/// <summary>
/// Handles PaymentFailedEvent and creates notifications
/// </summary>
public class PaymentFailedEventHandler : INotificationHandler<PaymentFailedEvent>
{
    private readonly IMediator _mediator;
    private readonly ILogger<PaymentFailedEventHandler> _logger;

    public PaymentFailedEventHandler(
        IMediator mediator,
        ILogger<PaymentFailedEventHandler> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    public async Task Handle(PaymentFailedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Handling PaymentFailedEvent for PaymentId: {PaymentId}, UserId: {UserId}",
            notification.PaymentId, notification.UserId);

        try
        {
            // Create in-app notification
            var inAppCommand = new CreateNotificationCommand
            {
                UserId = notification.UserId,
                Type = NotificationType.InApp,
                Title = "Payment Failed",
                Message = $"Your payment for booking {notification.BookingId} failed. Reason: {notification.FailureReason}",
                RelatedEntityType = "Payment",
                RelatedEntityId = notification.PaymentId
            };

            await _mediator.Send(inAppCommand, cancellationToken);

            // Create email notification
            var emailCommand = new CreateNotificationCommand
            {
                UserId = notification.UserId,
                Type = NotificationType.Email,
                Title = "Payment Failed",
                Message = $"Your payment for booking {notification.BookingId} failed. Reason: {notification.FailureReason}. Please try again or contact support.",
                RelatedEntityType = "Payment",
                RelatedEntityId = notification.PaymentId
            };

            await _mediator.Send(emailCommand, cancellationToken);

            _logger.LogInformation("Notifications created for PaymentFailedEvent: PaymentId {PaymentId}",
                notification.PaymentId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error handling PaymentFailedEvent for PaymentId: {PaymentId}",
                notification.PaymentId);
            // Don't throw - notification failures shouldn't break the payment flow
        }
    }
}


