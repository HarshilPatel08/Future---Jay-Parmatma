using Events.Domain.DomainEvents;
using MediatR;
using Microsoft.Extensions.Logging;
using Notifications.Application.Commands.CreateNotification;
using Notifications.Domain.Enums;

namespace Notifications.Application.EventHandlers;

/// <summary>
/// Handles EventApprovedEvent and creates notifications for organizers
/// </summary>
public class EventApprovedEventHandler : INotificationHandler<EventApprovedEvent>
{
    private readonly IMediator _mediator;
    private readonly ILogger<EventApprovedEventHandler> _logger;

    public EventApprovedEventHandler(
        IMediator mediator,
        ILogger<EventApprovedEventHandler> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    public async Task Handle(EventApprovedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Handling EventApprovedEvent for EventId: {EventId}, OrganizerId: {OrganizerId}",
            notification.EventId, notification.OrganizerId);

        try
        {
            // Create in-app notification for organizer
            var inAppCommand = new CreateNotificationCommand
            {
                UserId = notification.OrganizerId,
                Type = NotificationType.InApp,
                Title = "Event Approved",
                Message = $"Your event '{notification.EventTitle}' has been approved and is ready to publish.",
                RelatedEntityType = "Event",
                RelatedEntityId = notification.EventId
            };

            await _mediator.Send(inAppCommand, cancellationToken);

            // Create email notification
            var emailCommand = new CreateNotificationCommand
            {
                UserId = notification.OrganizerId,
                Type = NotificationType.Email,
                Title = "Event Approved",
                Message = $"Your event '{notification.EventTitle}' has been approved and is ready to publish. Event ID: {notification.EventId}",
                RelatedEntityType = "Event",
                RelatedEntityId = notification.EventId
            };

            await _mediator.Send(emailCommand, cancellationToken);

            _logger.LogInformation("Notifications created for EventApprovedEvent: EventId {EventId}",
                notification.EventId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error handling EventApprovedEvent for EventId: {EventId}",
                notification.EventId);
            // Don't throw - notification failures shouldn't break the event approval flow
        }
    }
}


