using SharedKernel.Domain;

namespace Bookings.Domain.DomainEvents;

/// <summary>
/// Domain event raised when a booking is confirmed
/// </summary>
public class BookingConfirmedEvent : IDomainEvent
{
    public Guid BookingId { get; }
    public Guid UserId { get; }
    public Guid EventId { get; }
    public DateTime ConfirmedAt { get; }
    public DateTime OccurredOn { get; }

    public BookingConfirmedEvent(
        Guid bookingId,
        Guid userId,
        Guid eventId,
        DateTime confirmedAt)
    {
        BookingId = bookingId;
        UserId = userId;
        EventId = eventId;
        ConfirmedAt = confirmedAt;
        OccurredOn = DateTime.UtcNow;
    }
}


