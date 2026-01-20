using Notifications.Domain.Enums;
using SharedKernel.Domain;

namespace Notifications.Domain.DomainEvents;

/// <summary>
/// Domain event raised when a notification is created
/// </summary>
public class NotificationCreatedEvent : IDomainEvent
{
    public Guid NotificationId { get; }
    public Guid UserId { get; }
    public NotificationType Type { get; }
    public string Title { get; }
    public DateTime OccurredOn { get; }
    
    public NotificationCreatedEvent(
        Guid notificationId,
        Guid userId,
        NotificationType type,
        string title,
        DateTime occurredOn)
    {
        NotificationId = notificationId;
        UserId = userId;
        Type = type;
        Title = title;
        OccurredOn = occurredOn;
    }
}


