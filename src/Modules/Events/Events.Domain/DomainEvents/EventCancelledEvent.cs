using SharedKernel.Domain;

namespace Events.Domain.DomainEvents;

public class EventCancelledEvent : IDomainEvent
{
    public Guid EventId { get; }
    public string EventTitle { get; }
    public Guid OrganizerId { get; }
    public string CancellationReason { get; }
    public DateTime OccurredOn { get; }

    public EventCancelledEvent(Guid eventId, string eventTitle, Guid organizerId, string cancellationReason)
    {
        EventId = eventId;
        EventTitle = eventTitle;
        OrganizerId = organizerId;
        CancellationReason = cancellationReason;
        OccurredOn = DateTime.UtcNow;
    }
}


