namespace Payments.Domain.Enums;

/// <summary>
/// Payment gateway providers
/// </summary>
public enum PaymentProvider
{
    /// <summary>
    /// Stripe payment gateway
    /// </summary>
    Stripe = 0,
    
    /// <summary>
    /// PayPal payment gateway
    /// </summary>
    PayPal = 1,
    
    /// <summary>
    /// Razorpay payment gateway
    /// </summary>
    Razorpay = 2
}


