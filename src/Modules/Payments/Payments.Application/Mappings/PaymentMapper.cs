using Payments.Application.DTOs;
using Payments.Domain.Entities;

namespace Payments.Application.Mappings;

/// <summary>
/// Static mapper for Payment entities to DTOs
/// </summary>
public static class PaymentMapper
{
    public static PaymentDto ToDto(Payment payment)
    {
        return new PaymentDto
        {
            Id = payment.Id,
            BookingId = payment.BookingId,
            UserId = payment.UserId,
            Amount = new MoneyDto
            {
                Amount = payment.Amount.Amount,
                Currency = payment.Amount.Currency
            },
            Status = payment.Status,
            Provider = payment.Provider,
            PaymentIntentId = payment.PaymentIntentId?.Value,
            FailureReason = payment.FailureReason,
            CancellationReason = payment.CancellationReason,
            CreatedAt = payment.CreatedAt,
            CompletedAt = payment.CompletedAt,
            FailedAt = payment.FailedAt,
            CancelledAt = payment.CancelledAt,
            RefundedAt = payment.RefundedAt
        };
    }
}


