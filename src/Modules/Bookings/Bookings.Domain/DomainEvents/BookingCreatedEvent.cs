using SharedKernel.Domain;

namespace Bookings.Domain.DomainEvents;

/// <summary>
/// Domain event raised when a booking is created
/// </summary>
public class BookingCreatedEvent : IDomainEvent
{
    public Guid BookingId { get; }
    public Guid UserId { get; }
    public Guid EventId { get; }
    public decimal TotalAmount { get; }
    public string Currency { get; }
    public int SeatCount { get; }
    public DateTime OccurredOn { get; }

    public BookingCreatedEvent(
        Guid bookingId,
        Guid userId,
        Guid eventId,
        decimal totalAmount,
        string currency,
        int seatCount)
    {
        BookingId = bookingId;
        UserId = userId;
        EventId = eventId;
        TotalAmount = totalAmount;
        Currency = currency;
        SeatCount = seatCount;
        OccurredOn = DateTime.UtcNow;
    }
}


