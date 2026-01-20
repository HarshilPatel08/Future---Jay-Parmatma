using Events.Domain.DomainEvents;
using MediatR;
using Microsoft.Extensions.Logging;
using Notifications.Application.Commands.CreateNotification;
using Notifications.Domain.Enums;

namespace Notifications.Application.EventHandlers;

/// <summary>
/// Handles EventRejectedEvent and creates notifications for organizers
/// </summary>
public class EventRejectedEventHandler : INotificationHandler<EventRejectedEvent>
{
    private readonly IMediator _mediator;
    private readonly ILogger<EventRejectedEventHandler> _logger;

    public EventRejectedEventHandler(
        IMediator mediator,
        ILogger<EventRejectedEventHandler> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    public async Task Handle(EventRejectedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Handling EventRejectedEvent for EventId: {EventId}, OrganizerId: {OrganizerId}",
            notification.EventId, notification.OrganizerId);

        try
        {
            // Create in-app notification for organizer
            var inAppCommand = new CreateNotificationCommand
            {
                UserId = notification.OrganizerId,
                Type = NotificationType.InApp,
                Title = "Event Rejected",
                Message = $"Your event '{notification.EventTitle}' was rejected. Reason: {notification.RejectionReason}",
                RelatedEntityType = "Event",
                RelatedEntityId = notification.EventId
            };

            await _mediator.Send(inAppCommand, cancellationToken);

            // Create email notification
            var emailCommand = new CreateNotificationCommand
            {
                UserId = notification.OrganizerId,
                Type = NotificationType.Email,
                Title = "Event Rejected",
                Message = $"Your event '{notification.EventTitle}' was rejected. Reason: {notification.RejectionReason}. Event ID: {notification.EventId}",
                RelatedEntityType = "Event",
                RelatedEntityId = notification.EventId
            };

            await _mediator.Send(emailCommand, cancellationToken);

            _logger.LogInformation("Notifications created for EventRejectedEvent: EventId {EventId}",
                notification.EventId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error handling EventRejectedEvent for EventId: {EventId}",
                notification.EventId);
            // Don't throw - notification failures shouldn't break the event rejection flow
        }
    }
}


