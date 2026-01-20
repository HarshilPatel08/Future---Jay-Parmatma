namespace Payments.Application.DTOs;

public class RefundPaymentRequestDto
{
    public decimal? Amount { get; set; } // Null for full refund
    public string? Reason { get; set; }
}


