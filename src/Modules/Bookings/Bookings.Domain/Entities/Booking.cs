using Bookings.Domain.DomainEvents;
using Bookings.Domain.Enums;
using Bookings.Domain.ValueObjects;
using SharedKernel.Domain;
using SharedKernel.Interfaces;

namespace Bookings.Domain.Entities;

/// <summary>
/// Booking aggregate root representing a user's booking for an event
/// </summary>
public class Booking : BaseEntity, IAggregateRoot
{
    public Guid UserId { get; private set; }
    public Guid EventId { get; private set; }
    public BookingStatus Status { get; private set; }
    public Money TotalAmount { get; private set; } = null!;
    
    private readonly List<BookingItem> _items = new();
    public IReadOnlyCollection<BookingItem> Items => _items.AsReadOnly();

    public DateTime? ReservedUntil { get; private set; }
    public DateTime? ConfirmedAt { get; private set; }
    public DateTime? CancelledAt { get; private set; }
    public string? CancellationReason { get; private set; }

    // Concurrency token (set by EF Core)
    public byte[] RowVersion { get; set; } = null!;

    private readonly List<IDomainEvent> _domainEvents = new();
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    private Booking() { } // EF Core

    public Booking(
        Guid userId,
        Guid eventId,
        List<BookingItem> items,
        Money totalAmount,
        TimeSpan reservationDuration)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("UserId cannot be empty.", nameof(userId));
        
        if (eventId == Guid.Empty)
            throw new ArgumentException("EventId cannot be empty.", nameof(eventId));
        
        if (items == null || items.Count == 0)
            throw new ArgumentException("Booking must have at least one item.", nameof(items));
        
        if (totalAmount == null)
            throw new ArgumentNullException(nameof(totalAmount));

        UserId = userId;
        EventId = eventId;
        Status = BookingStatus.Reserved;
        TotalAmount = totalAmount;
        _items.AddRange(items);
        ReservedUntil = DateTime.UtcNow.Add(reservationDuration);

        _domainEvents.Add(new BookingCreatedEvent(Id, UserId, EventId, TotalAmount.Amount, TotalAmount.Currency, items.Count));
    }

    public void Confirm()
    {
        if (Status != BookingStatus.Reserved)
            throw new InvalidOperationException("Only reserved bookings can be confirmed.");

        if (ReservedUntil.HasValue && DateTime.UtcNow > ReservedUntil.Value)
            throw new InvalidOperationException("Booking reservation has expired.");

        Status = BookingStatus.Confirmed;
        ConfirmedAt = DateTime.UtcNow;
        ReservedUntil = null;
        MarkAsUpdated();

        _domainEvents.Add(new BookingConfirmedEvent(Id, UserId, EventId, ConfirmedAt.Value));
    }

    public void Cancel(string reason)
    {
        if (Status != BookingStatus.Draft && Status != BookingStatus.Reserved)
            throw new InvalidOperationException("Only draft or reserved bookings can be cancelled.");

        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("Cancellation reason cannot be null or empty.", nameof(reason));

        Status = BookingStatus.Cancelled;
        CancelledAt = DateTime.UtcNow;
        CancellationReason = reason;
        ReservedUntil = null;
        MarkAsUpdated();

        _domainEvents.Add(new BookingCancelledEvent(Id, UserId, EventId, reason));
    }

    public bool IsExpired()
    {
        return Status == BookingStatus.Reserved && 
               ReservedUntil.HasValue && 
               DateTime.UtcNow > ReservedUntil.Value;
    }

    public List<Seat> GetSeats()
    {
        return _items.Select(item => item.GetSeat()).ToList();
    }

    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }
}

