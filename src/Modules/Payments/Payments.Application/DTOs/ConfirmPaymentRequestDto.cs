namespace Payments.Application.DTOs;

public class ConfirmPaymentRequestDto
{
    public Guid BookingId { get; set; }
    public string PaymentIntentId { get; set; } = null!;
}

