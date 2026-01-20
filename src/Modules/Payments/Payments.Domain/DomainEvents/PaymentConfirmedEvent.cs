using SharedKernel.Domain;

namespace Payments.Domain.DomainEvents;

/// <summary>
/// Domain event raised when a payment is confirmed/completed
/// </summary>
public class PaymentConfirmedEvent : IDomainEvent
{
    public Guid PaymentId { get; }
    public Guid BookingId { get; }
    public Guid UserId { get; }
    public string PaymentIntentId { get; }
    public DateTime ConfirmedAt { get; }
    public DateTime OccurredOn { get; }

    public PaymentConfirmedEvent(
        Guid paymentId,
        Guid bookingId,
        Guid userId,
        string paymentIntentId,
        DateTime confirmedAt)
    {
        PaymentId = paymentId;
        BookingId = bookingId;
        UserId = userId;
        PaymentIntentId = paymentIntentId;
        ConfirmedAt = confirmedAt;
        OccurredOn = DateTime.UtcNow;
    }
}


