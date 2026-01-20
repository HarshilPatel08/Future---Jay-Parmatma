using SharedKernel.Domain;

namespace Events.Domain.DomainEvents;

public class EventApprovedEvent : IDomainEvent
{
    public Guid EventId { get; }
    public string EventTitle { get; }
    public Guid OrganizerId { get; }
    public string? AdminNotes { get; }
    public DateTime OccurredOn { get; }

    public EventApprovedEvent(Guid eventId, string eventTitle, Guid organizerId, string? adminNotes = null)
    {
        EventId = eventId;
        EventTitle = eventTitle;
        OrganizerId = organizerId;
        AdminNotes = adminNotes;
        OccurredOn = DateTime.UtcNow;
    }
}


