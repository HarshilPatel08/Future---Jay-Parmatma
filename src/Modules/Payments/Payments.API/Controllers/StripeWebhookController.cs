using Payments.Application.Commands.ConfirmPayment;
using Payments.Application.Commands.FailPayment;
using Payments.Application.Commands.RefundPayment;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Stripe;
using System.Text;
using Infrastructure.Security;

namespace Payments.API.Controllers;

/// <summary>
/// Stripe webhook endpoint for payment events
/// </summary>
[ApiController]
[Route("api/webhooks/stripe")]
[IgnoreAntiforgeryToken] // Webhooks don't use CSRF tokens
public class StripeWebhookController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<StripeWebhookController> _logger;
    private readonly string _webhookSecret;
    private readonly IWebhookReplayProtectionService _replayProtection;

    public StripeWebhookController(
        IMediator mediator,
        IConfiguration configuration,
        ILogger<StripeWebhookController> logger,
        IWebhookReplayProtectionService replayProtection)
    {
        _mediator = mediator;
        _logger = logger;
        _replayProtection = replayProtection;
        
        _webhookSecret = configuration["Stripe:WebhookSecret"] ?? 
                        Environment.GetEnvironmentVariable("STRIPE_WEBHOOK_SECRET") ?? 
                        throw new InvalidOperationException("Stripe WebhookSecret not configured.");
    }

    /// <summary>
    /// Handle Stripe webhook events
    /// </summary>
    /// <returns>200 OK if event processed successfully</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> HandleWebhook()
    {
        var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();

        try
        {
            // Verify webhook signature
            var stripeEvent = EventUtility.ConstructEvent(
                json,
                Request.Headers["Stripe-Signature"],
                _webhookSecret,
                throwOnApiVersionMismatch: false);

            _logger.LogInformation("Received Stripe webhook event: {EventType} (ID: {EventId})",
                stripeEvent.Type, stripeEvent.Id);

            // Check for replay attacks
            if (await _replayProtection.IsEventProcessedAsync(stripeEvent.Id))
            {
                _logger.LogWarning("Duplicate webhook event detected and ignored: {EventId}", stripeEvent.Id);
                return Ok(); // Return 200 to prevent Stripe from retrying
            }

            // Mark event as processed before handling (prevents race conditions)
            await _replayProtection.MarkEventAsProcessedAsync(stripeEvent.Id);

            // Handle event idempotently
            await HandleStripeEventAsync(stripeEvent);

            return Ok();
        }
        catch (StripeException ex)
        {
            _logger.LogError(ex, "Stripe webhook signature verification failed");
            return BadRequest(new ProblemDetails
            {
                Title = "Webhook signature verification failed",
                Detail = ex.Message,
                Status = StatusCodes.Status400BadRequest
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing Stripe webhook event");
            // Return 200 OK to prevent Stripe from retrying
            // Log error for manual investigation
            return Ok();
        }
    }

    private async Task HandleStripeEventAsync(Event stripeEvent)
    {
        switch (stripeEvent.Type)
        {
            case Events.PaymentIntentSucceeded:
                await HandlePaymentIntentSucceededAsync(stripeEvent);
                break;

            case Events.PaymentIntentPaymentFailed:
                await HandlePaymentIntentPaymentFailedAsync(stripeEvent);
                break;

            case Events.ChargeRefunded:
                await HandleChargeRefundedAsync(stripeEvent);
                break;

            default:
                _logger.LogInformation("Unhandled Stripe event type: {EventType}", stripeEvent.Type);
                break;
        }
    }

    private async Task HandlePaymentIntentSucceededAsync(Event stripeEvent)
    {
        var paymentIntent = stripeEvent.Data.Object as PaymentIntent;
        if (paymentIntent == null)
        {
            _logger.LogWarning("PaymentIntentSucceeded event data is null");
            return;
        }

        _logger.LogInformation("Processing PaymentIntentSucceeded: {PaymentIntentId}", paymentIntent.Id);

        try
        {
            // Find booking ID from metadata
            if (!paymentIntent.Metadata.TryGetValue("bookingId", out var bookingIdStr) ||
                !Guid.TryParse(bookingIdStr, out var bookingId))
            {
                _logger.LogWarning("BookingId not found in payment intent metadata: {PaymentIntentId}", paymentIntent.Id);
                return;
            }

            // Get user ID from metadata
            if (!paymentIntent.Metadata.TryGetValue("userId", out var userIdStr) ||
                !Guid.TryParse(userIdStr, out var userId))
            {
                _logger.LogWarning("UserId not found in payment intent metadata: {PaymentIntentId}", paymentIntent.Id);
                return;
            }

            // Confirm payment (idempotent)
            var command = new ConfirmPaymentCommand
            {
                UserId = userId,
                BookingId = bookingId,
                PaymentIntentId = paymentIntent.Id
            };

            var result = await _mediator.Send(command);

            if (result.IsSuccess)
            {
                _logger.LogInformation("Payment confirmed successfully via webhook: {PaymentIntentId}", paymentIntent.Id);
            }
            else
            {
                _logger.LogWarning("Failed to confirm payment via webhook: {PaymentIntentId}, Error: {Error}",
                    paymentIntent.Id, result.Error);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error handling PaymentIntentSucceeded event: {PaymentIntentId}", paymentIntent.Id);
            throw; // Re-throw to trigger retry
        }
    }

    private async Task HandlePaymentIntentPaymentFailedAsync(Event stripeEvent)
    {
        var paymentIntent = stripeEvent.Data.Object as PaymentIntent;
        if (paymentIntent == null)
        {
            _logger.LogWarning("PaymentIntentPaymentFailed event data is null");
            return;
        }

        _logger.LogInformation("Processing PaymentIntentPaymentFailed: {PaymentIntentId}", paymentIntent.Id);

        try
        {
            // Find booking ID from metadata
            if (!paymentIntent.Metadata.TryGetValue("bookingId", out var bookingIdStr) ||
                !Guid.TryParse(bookingIdStr, out var bookingId))
            {
                _logger.LogWarning("BookingId not found in payment intent metadata: {PaymentIntentId}", paymentIntent.Id);
                return;
            }

            // Get user ID from metadata
            if (!paymentIntent.Metadata.TryGetValue("userId", out var userIdStr) ||
                !Guid.TryParse(userIdStr, out var userId))
            {
                _logger.LogWarning("UserId not found in payment intent metadata: {PaymentIntentId}", paymentIntent.Id);
                return;
            }

            // Fail payment (idempotent)
            var command = new FailPaymentCommand
            {
                UserId = userId,
                BookingId = bookingId,
                FailureReason = $"Payment failed: {paymentIntent.LastPaymentError?.Message ?? "Unknown error"}"
            };

            var result = await _mediator.Send(command);

            if (result.IsSuccess)
            {
                _logger.LogInformation("Payment failed successfully via webhook: {PaymentIntentId}", paymentIntent.Id);
            }
            else
            {
                _logger.LogWarning("Failed to process payment failure via webhook: {PaymentIntentId}, Error: {Error}",
                    paymentIntent.Id, result.Error);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error handling PaymentIntentPaymentFailed event: {PaymentIntentId}", paymentIntent.Id);
            throw; // Re-throw to trigger retry
        }
    }

    private async Task HandleChargeRefundedAsync(Event stripeEvent)
    {
        var charge = stripeEvent.Data.Object as Charge;
        if (charge == null)
        {
            _logger.LogWarning("ChargeRefunded event data is null");
            return;
        }

        _logger.LogInformation("Processing ChargeRefunded: {ChargeId}", charge.Id);

        try
        {
            // Get payment intent ID from charge
            var paymentIntentId = charge.PaymentIntentId;
            if (string.IsNullOrEmpty(paymentIntentId))
            {
                _logger.LogWarning("PaymentIntentId not found in charge: {ChargeId}", charge.Id);
                return;
            }

            // Find payment by payment intent ID
            // Note: This requires a query - for now, we'll log and handle manually
            // TODO: Add GetPaymentByIntentId query
            _logger.LogInformation("Refund processed for payment intent: {PaymentIntentId}. Manual refund processing may be required.",
                paymentIntentId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error handling ChargeRefunded event: {ChargeId}", charge.Id);
            throw; // Re-throw to trigger retry
        }
    }
}

