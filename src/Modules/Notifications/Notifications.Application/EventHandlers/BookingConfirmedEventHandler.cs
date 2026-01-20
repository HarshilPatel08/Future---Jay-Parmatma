using Bookings.Domain.DomainEvents;
using MediatR;
using Microsoft.Extensions.Logging;
using Notifications.Application.Commands.CreateNotification;
using Notifications.Domain.Enums;

namespace Notifications.Application.EventHandlers;

/// <summary>
/// Handles BookingConfirmedEvent and creates notifications
/// </summary>
public class BookingConfirmedEventHandler : INotificationHandler<BookingConfirmedEvent>
{
    private readonly IMediator _mediator;
    private readonly ILogger<BookingConfirmedEventHandler> _logger;

    public BookingConfirmedEventHandler(
        IMediator mediator,
        ILogger<BookingConfirmedEventHandler> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    public async Task Handle(BookingConfirmedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Handling BookingConfirmedEvent for BookingId: {BookingId}, UserId: {UserId}",
            notification.BookingId, notification.UserId);

        try
        {
            // Create in-app notification
            var inAppCommand = new CreateNotificationCommand
            {
                UserId = notification.UserId,
                Type = NotificationType.InApp,
                Title = "Booking Confirmed",
                Message = $"Your booking for event {notification.EventId} has been confirmed.",
                RelatedEntityType = "Booking",
                RelatedEntityId = notification.BookingId
            };

            await _mediator.Send(inAppCommand, cancellationToken);

            // Create email notification
            var emailCommand = new CreateNotificationCommand
            {
                UserId = notification.UserId,
                Type = NotificationType.Email,
                Title = "Booking Confirmed",
                Message = $"Your booking for event {notification.EventId} has been confirmed. Booking ID: {notification.BookingId}",
                RelatedEntityType = "Booking",
                RelatedEntityId = notification.BookingId
            };

            await _mediator.Send(emailCommand, cancellationToken);

            _logger.LogInformation("Notifications created for BookingConfirmedEvent: BookingId {BookingId}",
                notification.BookingId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error handling BookingConfirmedEvent for BookingId: {BookingId}",
                notification.BookingId);
            // Don't throw - notification failures shouldn't break the booking flow
        }
    }
}


