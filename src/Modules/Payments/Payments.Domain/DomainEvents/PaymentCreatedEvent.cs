using SharedKernel.Domain;

namespace Payments.Domain.DomainEvents;

/// <summary>
/// Domain event raised when a payment is created
/// </summary>
public class PaymentCreatedEvent : IDomainEvent
{
    public Guid PaymentId { get; }
    public Guid BookingId { get; }
    public Guid UserId { get; }
    public decimal Amount { get; }
    public string Currency { get; }
    public string Provider { get; }
    public DateTime OccurredOn { get; }

    public PaymentCreatedEvent(
        Guid paymentId,
        Guid bookingId,
        Guid userId,
        decimal amount,
        string currency,
        string provider)
    {
        PaymentId = paymentId;
        BookingId = bookingId;
        UserId = userId;
        Amount = amount;
        Currency = currency;
        Provider = provider;
        OccurredOn = DateTime.UtcNow;
    }
}


