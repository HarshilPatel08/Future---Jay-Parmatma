using SharedKernel.Domain;

namespace Payments.Domain.DomainEvents;

/// <summary>
/// Domain event raised when a payment is cancelled
/// </summary>
public class PaymentCancelledEvent : IDomainEvent
{
    public Guid PaymentId { get; }
    public Guid BookingId { get; }
    public Guid UserId { get; }
    public string CancellationReason { get; }
    public DateTime OccurredOn { get; }

    public PaymentCancelledEvent(
        Guid paymentId,
        Guid bookingId,
        Guid userId,
        string cancellationReason)
    {
        PaymentId = paymentId;
        BookingId = bookingId;
        UserId = userId;
        CancellationReason = cancellationReason;
        OccurredOn = DateTime.UtcNow;
    }
}


