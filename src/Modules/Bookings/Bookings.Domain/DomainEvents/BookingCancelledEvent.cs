using SharedKernel.Domain;

namespace Bookings.Domain.DomainEvents;

/// <summary>
/// Domain event raised when a booking is cancelled
/// </summary>
public class BookingCancelledEvent : IDomainEvent
{
    public Guid BookingId { get; }
    public Guid UserId { get; }
    public Guid EventId { get; }
    public string CancellationReason { get; }
    public DateTime OccurredOn { get; }

    public BookingCancelledEvent(
        Guid bookingId,
        Guid userId,
        Guid eventId,
        string cancellationReason)
    {
        BookingId = bookingId;
        UserId = userId;
        EventId = eventId;
        CancellationReason = cancellationReason;
        OccurredOn = DateTime.UtcNow;
    }
}


