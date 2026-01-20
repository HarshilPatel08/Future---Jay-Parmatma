using Payments.Domain.ValueObjects;

namespace Payments.Domain.Interfaces;

/// <summary>
/// Payment gateway interface for external payment providers
/// </summary>
public interface IPaymentGateway
{
    /// <summary>
    /// Create a payment intent with the payment gateway
    /// </summary>
    /// <param name="amount">Payment amount</param>
    /// <param name="currency">Currency code</param>
    /// <param name="metadata">Additional metadata (booking ID, user ID, etc.)</param>
    /// <returns>Payment intent ID from gateway</returns>
    Task<PaymentIntentId> CreatePaymentIntentAsync(
        Money amount,
        Dictionary<string, string>? metadata = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Confirm a payment with the payment gateway
    /// </summary>
    /// <param name="paymentIntentId">Payment intent ID</param>
    /// <returns>True if payment was confirmed successfully</returns>
    Task<bool> ConfirmPaymentAsync(
        PaymentIntentId paymentIntentId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Cancel a payment with the payment gateway
    /// </summary>
    /// <param name="paymentIntentId">Payment intent ID</param>
    /// <returns>True if payment was cancelled successfully</returns>
    Task<bool> CancelPaymentAsync(
        PaymentIntentId paymentIntentId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Refund a payment with the payment gateway
    /// </summary>
    /// <param name="paymentIntentId">Payment intent ID</param>
    /// <param name="amount">Refund amount (null for full refund)</param>
    /// <returns>Refund ID from gateway</returns>
    Task<string> RefundPaymentAsync(
        PaymentIntentId paymentIntentId,
        Money? amount = null,
        CancellationToken cancellationToken = default);
}


