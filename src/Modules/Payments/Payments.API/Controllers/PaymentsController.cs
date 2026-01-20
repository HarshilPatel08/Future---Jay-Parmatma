using Payments.Application.Commands.CancelPayment;
using Payments.Application.Commands.ConfirmPayment;
using Payments.Application.Commands.CreatePaymentIntent;
using Payments.Application.Commands.RefundPayment;
using Payments.Application.DTOs;
using Payments.Application.Queries.GetPaymentById;
using Payments.Application.Queries.GetPaymentsByUser;
using Payments.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Payments.API.Controllers;

/// <summary>
/// Payment management endpoints
/// </summary>
[ApiController]
[Route("api/payments")]
[Authorize]
public class PaymentsController : ControllerBase
{
    private readonly IMediator _mediator;

    public PaymentsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    private Guid GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            throw new UnauthorizedAccessException("Invalid user context");
        }
        return userId;
    }

    /// <summary>
    /// Create a payment intent for a booking
    /// </summary>
    /// <param name="request">Payment intent creation details</param>
    /// <returns>Payment intent with client secret</returns>
    [HttpPost("intents")]
    [Authorize(Policy = "PaymentsCreate")]
    [ProducesResponseType(typeof(CreatePaymentIntentResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreatePaymentIntent([FromBody] CreatePaymentIntentRequestDto request)
    {
        var userId = GetCurrentUserId();

        var command = new CreatePaymentIntentCommand
        {
            UserId = userId,
            BookingId = request.BookingId
        };

        var result = await _mediator.Send(command);

        if (result.IsFailure)
        {
            if (result.Error?.Contains("locked") == true || 
                result.Error?.Contains("unavailable") == true ||
                result.Error?.Contains("capacity") == true)
            {
                return Conflict(new ProblemDetails
                {
                    Title = "Payment intent creation conflict",
                    Detail = result.Error,
                    Status = StatusCodes.Status409Conflict
                });
            }

            return BadRequest(new ProblemDetails
            {
                Title = "Error creating payment intent",
                Detail = result.Error,
                Status = StatusCodes.Status400BadRequest
            });
        }

        return CreatedAtAction(
            nameof(GetPayment),
            new { id = result.Value!.Payment.Id },
            result.Value);
    }

    /// <summary>
    /// Confirm a payment after successful gateway confirmation
    /// </summary>
    /// <param name="request">Payment confirmation details (includes BookingId and PaymentIntentId)</param>
    /// <returns>Confirmed payment</returns>
    [HttpPost("confirm")]
    [Authorize(Policy = "PaymentsConfirm")]
    [ProducesResponseType(typeof(PaymentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ConfirmPayment([FromBody] ConfirmPaymentRequestDto request)
    {
        var userId = GetCurrentUserId();

        var command = new ConfirmPaymentCommand
        {
            UserId = userId,
            BookingId = request.BookingId,
            PaymentIntentId = request.PaymentIntentId
        };

        var result = await _mediator.Send(command);

        if (result.IsFailure)
        {
            if (result.Error?.Contains("not found") == true)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "Payment not found",
                    Detail = result.Error,
                    Status = StatusCodes.Status404NotFound
                });
            }

            return BadRequest(new ProblemDetails
            {
                Title = "Error confirming payment",
                Detail = result.Error,
                Status = StatusCodes.Status400BadRequest
            });
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Confirm a payment for a specific booking
    /// </summary>
    /// <param name="bookingId">Booking ID</param>
    /// <param name="request">Payment confirmation details</param>
    /// <returns>Confirmed payment</returns>
    [HttpPost("bookings/{bookingId}/confirm")]
    [Authorize(Policy = "PaymentsConfirm")]
    [ProducesResponseType(typeof(PaymentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ConfirmPaymentForBooking(Guid bookingId, [FromBody] ConfirmPaymentRequestDto request)
    {
        var userId = GetCurrentUserId();

        var command = new ConfirmPaymentCommand
        {
            UserId = userId,
            BookingId = bookingId,
            PaymentIntentId = request.PaymentIntentId
        };

        var result = await _mediator.Send(command);

        if (result.IsFailure)
        {
            if (result.Error?.Contains("not found") == true)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "Payment not found",
                    Detail = result.Error,
                    Status = StatusCodes.Status404NotFound
                });
            }

            return BadRequest(new ProblemDetails
            {
                Title = "Error confirming payment",
                Detail = result.Error,
                Status = StatusCodes.Status400BadRequest
            });
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Cancel a pending payment
    /// </summary>
    /// <param name="bookingId">Booking ID</param>
    /// <param name="request">Cancellation details</param>
    /// <returns>Cancelled payment</returns>
    [HttpPost("bookings/{bookingId}/cancel")]
    [Authorize(Policy = "PaymentsCancel")]
    [ProducesResponseType(typeof(PaymentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CancelPayment(Guid bookingId, [FromBody] CancelPaymentRequestDto? request)
    {
        var userId = GetCurrentUserId();

        var command = new CancelPaymentCommand
        {
            UserId = userId,
            BookingId = bookingId,
            Reason = request?.Reason ?? "User cancellation"
        };

        var result = await _mediator.Send(command);

        if (result.IsFailure)
        {
            if (result.Error?.Contains("not found") == true)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "Payment not found",
                    Detail = result.Error,
                    Status = StatusCodes.Status404NotFound
                });
            }

            return BadRequest(new ProblemDetails
            {
                Title = "Error cancelling payment",
                Detail = result.Error,
                Status = StatusCodes.Status400BadRequest
            });
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Refund a completed payment
    /// </summary>
    /// <param name="id">Payment ID</param>
    /// <param name="request">Refund details</param>
    /// <returns>Refunded payment</returns>
    [HttpPost("{id}/refund")]
    [Authorize(Policy = "PaymentsRefund")]
    [ProducesResponseType(typeof(PaymentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RefundPayment(Guid id, [FromBody] RefundPaymentRequestDto? request)
    {
        var userId = GetCurrentUserId();

        var command = new RefundPaymentCommand
        {
            UserId = userId,
            PaymentId = id,
            RefundAmount = request?.Amount,
            Reason = request?.Reason
        };

        var result = await _mediator.Send(command);

        if (result.IsFailure)
        {
            if (result.Error?.Contains("not found") == true)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "Payment not found",
                    Detail = result.Error,
                    Status = StatusCodes.Status404NotFound
                });
            }

            return BadRequest(new ProblemDetails
            {
                Title = "Error refunding payment",
                Detail = result.Error,
                Status = StatusCodes.Status400BadRequest
            });
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Get a specific payment
    /// </summary>
    /// <param name="id">Payment ID</param>
    /// <returns>Payment details</returns>
    [HttpGet("{id}")]
    [Authorize(Policy = "PaymentsReadOwn")]
    [ProducesResponseType(typeof(PaymentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPayment(Guid id)
    {
        var userId = GetCurrentUserId();

        var query = new GetPaymentByIdQuery
        {
            PaymentId = id,
            UserId = userId
        };

        var result = await _mediator.Send(query);

        if (result.IsFailure)
        {
            return NotFound(new ProblemDetails
            {
                Title = "Payment not found",
                Detail = result.Error,
                Status = StatusCodes.Status404NotFound
            });
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Get current user's payments (paginated)
    /// </summary>
    /// <param name="status">Filter by payment status (optional)</param>
    /// <param name="page">Page number (default: 1)</param>
    /// <param name="pageSize">Page size (default: 20, max: 100)</param>
    /// <returns>Paginated list of user's payments</returns>
    [HttpGet("my")]
    [Authorize(Policy = "PaymentsReadOwn")]
    [ProducesResponseType(typeof(PagedResultDto<PaymentDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetMyPayments(
        [FromQuery] PaymentStatus? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var userId = GetCurrentUserId();

        // Validate pagination
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;
        if (pageSize > 100) pageSize = 100;

        var query = new GetPaymentsByUserQuery
        {
            UserId = userId,
            StatusFilter = status,
            Page = page,
            PageSize = pageSize
        };

        var result = await _mediator.Send(query);

        if (result.IsFailure)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Error retrieving payments",
                Detail = result.Error,
                Status = StatusCodes.Status400BadRequest
            });
        }

        return Ok(result.Value);
    }
}
