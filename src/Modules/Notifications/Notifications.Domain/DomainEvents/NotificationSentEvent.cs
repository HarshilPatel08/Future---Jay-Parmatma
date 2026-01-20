using Notifications.Domain.Enums;
using SharedKernel.Domain;

namespace Notifications.Domain.DomainEvents;

/// <summary>
/// Domain event raised when a notification is successfully sent
/// </summary>
public class NotificationSentEvent : IDomainEvent
{
    public Guid NotificationId { get; }
    public Guid UserId { get; }
    public NotificationType Type { get; }
    public DateTime SentAt { get; }
    public DateTime OccurredOn { get; }
    
    public NotificationSentEvent(
        Guid notificationId,
        Guid userId,
        NotificationType type,
        DateTime sentAt)
    {
        NotificationId = notificationId;
        UserId = userId;
        Type = type;
        SentAt = sentAt;
        OccurredOn = DateTime.UtcNow;
    }
}


