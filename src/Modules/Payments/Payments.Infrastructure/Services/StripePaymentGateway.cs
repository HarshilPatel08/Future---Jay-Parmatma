using Payments.Domain.Interfaces;
using Payments.Domain.ValueObjects;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Stripe;
using Stripe.Checkout;

namespace Payments.Infrastructure.Services;

/// <summary>
/// Stripe payment gateway implementation
/// </summary>
public class StripePaymentGateway : IPaymentGateway
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<StripePaymentGateway> _logger;
    private readonly string _secretKey;
    private readonly string _webhookSecret;

    public StripePaymentGateway(IConfiguration configuration, ILogger<StripePaymentGateway> logger)
    {
        _configuration = configuration;
        _logger = logger;
        
        _secretKey = _configuration["Stripe:SecretKey"] ?? 
                     Environment.GetEnvironmentVariable("STRIPE_SECRET_KEY") ?? 
                     throw new InvalidOperationException("Stripe SecretKey not configured.");
        
        _webhookSecret = _configuration["Stripe:WebhookSecret"] ?? 
                        Environment.GetEnvironmentVariable("STRIPE_WEBHOOK_SECRET") ?? 
                        string.Empty;

        StripeConfiguration.ApiKey = _secretKey;
    }

    public async Task<PaymentIntentId> CreatePaymentIntentAsync(
        Money amount,
        Dictionary<string, string>? metadata = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var options = new PaymentIntentCreateOptions
            {
                Amount = (long)(amount.Amount * 100), // Convert to cents
                Currency = amount.Currency.ToLowerInvariant(),
                PaymentMethodTypes = new List<string> { "card" },
                Metadata = metadata ?? new Dictionary<string, string>()
            };

            var service = new PaymentIntentService();
            var paymentIntent = await service.CreateAsync(options, cancellationToken: cancellationToken);

            _logger.LogInformation("Created Stripe payment intent: {PaymentIntentId} for amount {Amount} {Currency}",
                paymentIntent.Id, amount.Amount, amount.Currency);

            return PaymentIntentId.Create(paymentIntent.Id);
        }
        catch (StripeException ex)
        {
            _logger.LogError(ex, "Stripe error creating payment intent for amount {Amount} {Currency}",
                amount.Amount, amount.Currency);
            throw new InvalidOperationException($"Failed to create payment intent: {ex.Message}", ex);
        }
    }

    public async Task<bool> ConfirmPaymentAsync(
        PaymentIntentId paymentIntentId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var service = new PaymentIntentService();
            var paymentIntent = await service.GetAsync(paymentIntentId.Value, cancellationToken: cancellationToken);

            if (paymentIntent.Status == "succeeded")
            {
                _logger.LogInformation("Payment intent {PaymentIntentId} already confirmed", paymentIntentId.Value);
                return true;
            }

            if (paymentIntent.Status != "requires_confirmation" && paymentIntent.Status != "requires_payment_method")
            {
                _logger.LogWarning("Payment intent {PaymentIntentId} cannot be confirmed. Status: {Status}",
                    paymentIntentId.Value, paymentIntent.Status);
                return false;
            }

            var confirmOptions = new PaymentIntentConfirmOptions();
            var confirmedIntent = await service.ConfirmAsync(paymentIntentId.Value, confirmOptions, cancellationToken: cancellationToken);

            var success = confirmedIntent.Status == "succeeded";
            _logger.LogInformation("Payment intent {PaymentIntentId} confirmation result: {Status}",
                paymentIntentId.Value, confirmedIntent.Status);

            return success;
        }
        catch (StripeException ex)
        {
            _logger.LogError(ex, "Stripe error confirming payment intent {PaymentIntentId}", paymentIntentId.Value);
            return false;
        }
    }

    public async Task<bool> CancelPaymentAsync(
        PaymentIntentId paymentIntentId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var service = new PaymentIntentService();
            var cancelOptions = new PaymentIntentCancelOptions
            {
                CancellationReason = PaymentIntentCancellationReason.RequestedByCustomer
            };

            var cancelledIntent = await service.CancelAsync(paymentIntentId.Value, cancelOptions, cancellationToken: cancellationToken);

            var success = cancelledIntent.Status == "canceled";
            _logger.LogInformation("Payment intent {PaymentIntentId} cancellation result: {Status}",
                paymentIntentId.Value, cancelledIntent.Status);

            return success;
        }
        catch (StripeException ex)
        {
            _logger.LogError(ex, "Stripe error cancelling payment intent {PaymentIntentId}", paymentIntentId.Value);
            return false;
        }
    }

    public async Task<string> RefundPaymentAsync(
        PaymentIntentId paymentIntentId,
        Money? amount = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var service = new RefundService();
            var options = new RefundCreateOptions
            {
                PaymentIntent = paymentIntentId.Value
            };

            if (amount != null)
            {
                options.Amount = (long)(amount.Amount * 100); // Convert to cents
            }

            var refund = await service.CreateAsync(options, cancellationToken: cancellationToken);

            _logger.LogInformation("Created refund {RefundId} for payment intent {PaymentIntentId}",
                refund.Id, paymentIntentId.Value);

            return refund.Id;
        }
        catch (StripeException ex)
        {
            _logger.LogError(ex, "Stripe error refunding payment intent {PaymentIntentId}", paymentIntentId.Value);
            throw new InvalidOperationException($"Failed to refund payment: {ex.Message}", ex);
        }
    }
}


