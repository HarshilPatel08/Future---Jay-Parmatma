using SharedKernel.Domain;

namespace Events.Domain.DomainEvents;

public class EventPublishedEvent : IDomainEvent
{
    public Guid EventId { get; }
    public string EventTitle { get; }
    public Guid OrganizerId { get; }
    public DateTime OccurredOn { get; }

    public EventPublishedEvent(Guid eventId, string eventTitle, Guid organizerId)
    {
        EventId = eventId;
        EventTitle = eventTitle;
        OrganizerId = organizerId;
        OccurredOn = DateTime.UtcNow;
    }
}


