using Payments.Domain.DomainEvents;
using Payments.Domain.Enums;
using Payments.Domain.ValueObjects;
using SharedKernel.Domain;
using SharedKernel.Interfaces;

namespace Payments.Domain.Entities;

/// <summary>
/// Payment aggregate root representing a payment transaction
/// </summary>
public class Payment : BaseEntity, IAggregateRoot
{
    public Guid BookingId { get; private set; }
    public Guid UserId { get; private set; }
    public Money Amount { get; private set; } = null!;
    public PaymentStatus Status { get; private set; }
    public PaymentProvider Provider { get; private set; }
    public PaymentIntentId? PaymentIntentId { get; private set; }
    public string? FailureReason { get; private set; }
    public string? CancellationReason { get; private set; }
    public DateTime? CompletedAt { get; private set; }
    public DateTime? FailedAt { get; private set; }
    public DateTime? CancelledAt { get; private set; }
    public DateTime? RefundedAt { get; private set; }

    // Concurrency token (set by EF Core)
    public byte[] RowVersion { get; set; } = null!;

    private readonly List<IDomainEvent> _domainEvents = new();
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    private Payment() { } // EF Core

    public Payment(
        Guid bookingId,
        Guid userId,
        Money amount,
        PaymentProvider provider,
        PaymentIntentId? paymentIntentId = null)
    {
        if (bookingId == Guid.Empty)
            throw new ArgumentException("BookingId cannot be empty.", nameof(bookingId));
        
        if (userId == Guid.Empty)
            throw new ArgumentException("UserId cannot be empty.", nameof(userId));
        
        if (amount == null)
            throw new ArgumentNullException(nameof(amount));

        BookingId = bookingId;
        UserId = userId;
        Amount = amount;
        Provider = provider;
        PaymentIntentId = paymentIntentId;
        Status = PaymentStatus.Pending;

        _domainEvents.Add(new PaymentCreatedEvent(
            Id,
            BookingId,
            UserId,
            Amount.Amount,
            Amount.Currency,
            Provider.ToString()));
    }

    public void Confirm(PaymentIntentId paymentIntentId)
    {
        if (Status != PaymentStatus.Pending)
            throw new InvalidOperationException($"Only pending payments can be confirmed. Current status: {Status}");

        if (paymentIntentId == null)
            throw new ArgumentNullException(nameof(paymentIntentId));

        Status = PaymentStatus.Completed;
        PaymentIntentId = paymentIntentId;
        CompletedAt = DateTime.UtcNow;
        FailureReason = null;
        CancellationReason = null;
        MarkAsUpdated();

        _domainEvents.Add(new PaymentConfirmedEvent(
            Id,
            BookingId,
            UserId,
            paymentIntentId.Value,
            CompletedAt.Value));
    }

    public void Fail(string reason)
    {
        if (Status != PaymentStatus.Pending)
            throw new InvalidOperationException($"Only pending payments can be failed. Current status: {Status}");

        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("Failure reason cannot be null or empty.", nameof(reason));

        Status = PaymentStatus.Failed;
        FailureReason = reason;
        FailedAt = DateTime.UtcNow;
        MarkAsUpdated();

        _domainEvents.Add(new PaymentFailedEvent(
            Id,
            BookingId,
            UserId,
            reason));
    }

    public void Cancel(string reason)
    {
        if (Status != PaymentStatus.Pending)
            throw new InvalidOperationException($"Only pending payments can be cancelled. Current status: {Status}");

        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("Cancellation reason cannot be null or empty.", nameof(reason));

        Status = PaymentStatus.Cancelled;
        CancellationReason = reason;
        CancelledAt = DateTime.UtcNow;
        MarkAsUpdated();

        _domainEvents.Add(new PaymentCancelledEvent(
            Id,
            BookingId,
            UserId,
            reason));
    }

    public void Refund(string? reason = null)
    {
        if (Status != PaymentStatus.Completed)
            throw new InvalidOperationException($"Only completed payments can be refunded. Current status: {Status}");

        Status = PaymentStatus.Refunded;
        CancellationReason = reason;
        RefundedAt = DateTime.UtcNow;
        MarkAsUpdated();

        // Note: Could raise PaymentRefundedEvent if needed
    }

    public void UpdatePaymentIntentId(PaymentIntentId paymentIntentId)
    {
        if (paymentIntentId == null)
            throw new ArgumentNullException(nameof(paymentIntentId));

        PaymentIntentId = paymentIntentId;
        MarkAsUpdated();
    }

    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }
}


