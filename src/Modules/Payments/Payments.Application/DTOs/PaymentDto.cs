using Payments.Domain.Enums;

namespace Payments.Application.DTOs;

public class PaymentDto
{
    public Guid Id { get; set; }
    public Guid BookingId { get; set; }
    public Guid UserId { get; set; }
    public MoneyDto Amount { get; set; } = null!;
    public PaymentStatus Status { get; set; }
    public PaymentProvider Provider { get; set; }
    public string? PaymentIntentId { get; set; }
    public string? FailureReason { get; set; }
    public string? CancellationReason { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public DateTime? FailedAt { get; set; }
    public DateTime? CancelledAt { get; set; }
    public DateTime? RefundedAt { get; set; }
}


