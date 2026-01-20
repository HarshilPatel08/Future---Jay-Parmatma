using Notifications.Domain.Enums;
using SharedKernel.Domain;

namespace Notifications.Domain.DomainEvents;

/// <summary>
/// Domain event raised when a notification fails to send
/// </summary>
public class NotificationFailedEvent : IDomainEvent
{
    public Guid NotificationId { get; }
    public Guid UserId { get; }
    public NotificationType Type { get; }
    public string FailureReason { get; }
    public int RetryCount { get; }
    public DateTime OccurredOn { get; }
    
    public NotificationFailedEvent(
        Guid notificationId,
        Guid userId,
        NotificationType type,
        string failureReason,
        int retryCount)
    {
        NotificationId = notificationId;
        UserId = userId;
        Type = type;
        FailureReason = failureReason;
        RetryCount = retryCount;
        OccurredOn = DateTime.UtcNow;
    }
}


