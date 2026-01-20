using SharedKernel.Domain;

namespace Payments.Domain.DomainEvents;

/// <summary>
/// Domain event raised when a payment fails
/// </summary>
public class PaymentFailedEvent : IDomainEvent
{
    public Guid PaymentId { get; }
    public Guid BookingId { get; }
    public Guid UserId { get; }
    public string FailureReason { get; }
    public DateTime OccurredOn { get; }

    public PaymentFailedEvent(
        Guid paymentId,
        Guid bookingId,
        Guid userId,
        string failureReason)
    {
        PaymentId = paymentId;
        BookingId = bookingId;
        UserId = userId;
        FailureReason = failureReason;
        OccurredOn = DateTime.UtcNow;
    }
}


