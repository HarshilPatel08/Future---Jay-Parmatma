using SharedKernel.Domain;

namespace Events.Domain.DomainEvents;

public class EventRejectedEvent : IDomainEvent
{
    public Guid EventId { get; }
    public string EventTitle { get; }
    public Guid OrganizerId { get; }
    public string RejectionReason { get; }
    public DateTime OccurredOn { get; }

    public EventRejectedEvent(Guid eventId, string eventTitle, Guid organizerId, string rejectionReason)
    {
        EventId = eventId;
        EventTitle = eventTitle;
        OrganizerId = organizerId;
        RejectionReason = rejectionReason;
        OccurredOn = DateTime.UtcNow;
    }
}


