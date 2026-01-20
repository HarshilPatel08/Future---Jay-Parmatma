using Notifications.Domain.DomainEvents;
using Notifications.Domain.Enums;
using SharedKernel.Domain;

namespace Notifications.Domain.Entities;

/// <summary>
/// Notification aggregate root
/// </summary>
public class Notification : BaseEntity, IAggregateRoot
{
    public Guid UserId { get; private set; }
    public NotificationType Type { get; private set; }
    public NotificationStatus Status { get; private set; }
    
    public string Title { get; private set; } = null!;
    public string Message { get; private set; } = null!;
    public string? EmailAddress { get; private set; }
    
    public string? RelatedEntityType { get; private set; } // e.g., "Booking", "Event", "Payment"
    public Guid? RelatedEntityId { get; private set; }
    
    public DateTime? SentAt { get; private set; }
    public string? FailureReason { get; private set; }
    public int RetryCount { get; private set; }
    
    public bool IsRead { get; private set; }
    public DateTime? ReadAt { get; private set; }
    
    // Domain events
    private readonly List<IDomainEvent> _domainEvents = new();
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();
    
    private Notification() { } // EF Core
    
    public Notification(
        Guid userId,
        NotificationType type,
        string title,
        string message,
        string? emailAddress = null,
        string? relatedEntityType = null,
        Guid? relatedEntityId = null)
    {
        UserId = userId;
        Type = type;
        Status = NotificationStatus.Pending;
        Title = title;
        Message = message;
        EmailAddress = emailAddress;
        RelatedEntityType = relatedEntityType;
        RelatedEntityId = relatedEntityId;
        RetryCount = 0;
        IsRead = false;
        
        _domainEvents.Add(new NotificationCreatedEvent(
            Id,
            UserId,
            Type,
            Title,
            DateTime.UtcNow));
    }
    
    public void MarkAsSent()
    {
        if (Status != NotificationStatus.Pending)
            throw new InvalidOperationException($"Only pending notifications can be marked as sent. Current status: {Status}");
        
        Status = NotificationStatus.Sent;
        SentAt = DateTime.UtcNow;
        FailureReason = null;
        MarkAsUpdated();
        
        _domainEvents.Add(new NotificationSentEvent(
            Id,
            UserId,
            Type,
            SentAt.Value));
    }
    
    public void MarkAsFailed(string reason)
    {
        if (Status != NotificationStatus.Pending)
            throw new InvalidOperationException($"Only pending notifications can be marked as failed. Current status: {Status}");
        
        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("Failure reason cannot be null or empty.", nameof(reason));
        
        Status = NotificationStatus.Failed;
        FailureReason = reason;
        RetryCount++;
        MarkAsUpdated();
        
        _domainEvents.Add(new NotificationFailedEvent(
            Id,
            UserId,
            Type,
            reason,
            RetryCount));
    }
    
    public void MarkAsRead()
    {
        if (IsRead)
            return; // Idempotent
        
        IsRead = true;
        ReadAt = DateTime.UtcNow;
        MarkAsUpdated();
    }
    
    public void IncrementRetryCount()
    {
        RetryCount++;
        MarkAsUpdated();
    }
    
    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }
}

