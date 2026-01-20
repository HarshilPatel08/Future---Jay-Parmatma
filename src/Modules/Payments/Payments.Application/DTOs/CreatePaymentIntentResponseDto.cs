namespace Payments.Application.DTOs;

public class CreatePaymentIntentResponseDto
{
    public PaymentDto Payment { get; set; } = null!;
    public string PaymentIntentId { get; set; } = null!;
    public string ClientSecret { get; set; } = null!; // For Stripe, etc.
}


