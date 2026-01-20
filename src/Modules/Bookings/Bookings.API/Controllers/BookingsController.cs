using Bookings.Application.Commands.CancelBooking;
using Bookings.Application.Commands.ConfirmBooking;
using Bookings.Application.Commands.CreateBooking;
using Bookings.Application.DTOs;
using Bookings.Application.Queries.GetBookingById;
using Bookings.Application.Queries.GetUserBookings;
using Bookings.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Bookings.API.Controllers;

/// <summary>
/// Booking management endpoints
/// </summary>
[ApiController]
[Route("api/bookings")]
[Authorize]
public class BookingsController : ControllerBase
{
    private readonly IMediator _mediator;

    public BookingsController(IMediator mediator)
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
    /// Create a new booking and reserve seats
    /// </summary>
    /// <param name="request">Booking creation details</param>
    /// <returns>Created booking with reservation details</returns>
    [HttpPost]
    [Authorize(Policy = "BookingsCreate")]
    [ProducesResponseType(typeof(CreateBookingResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateBooking([FromBody] CreateBookingRequestDto request)
    {
        var userId = GetCurrentUserId();

        var command = new CreateBookingCommand
        {
            UserId = userId,
            EventId = request.EventId,
            Seats = request.Seats
        };

        var result = await _mediator.Send(command);

        if (result.IsFailure)
        {
            // Check for concurrency/seat locking conflicts
            if (result.Error?.Contains("locked") == true || 
                result.Error?.Contains("unavailable") == true ||
                result.Error?.Contains("capacity") == true)
            {
                return Conflict(new ProblemDetails
                {
                    Title = "Booking conflict",
                    Detail = result.Error,
                    Status = StatusCodes.Status409Conflict
                });
            }

            return BadRequest(new ProblemDetails
            {
                Title = "Error creating booking",
                Detail = result.Error,
                Status = StatusCodes.Status400BadRequest
            });
        }

        return CreatedAtAction(
            nameof(GetBooking),
            new { id = result.Value!.Booking.Id },
            result.Value);
    }

    /// <summary>
    /// Confirm a booking after payment
    /// </summary>
    /// <param name="id">Booking ID</param>
    /// <returns>Confirmed booking</returns>
    [HttpPost("{id}/confirm")]
    [Authorize(Policy = "BookingsCreate")] // Users who can create can confirm their own bookings
    [ProducesResponseType(typeof(BookingDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ConfirmBooking(Guid id)
    {
        var userId = GetCurrentUserId();

        var command = new ConfirmBookingCommand
        {
            BookingId = id,
            UserId = userId
        };

        var result = await _mediator.Send(command);

        if (result.IsFailure)
        {
            if (result.Error?.Contains("not found") == true)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "Booking not found",
                    Detail = result.Error,
                    Status = StatusCodes.Status404NotFound
                });
            }

            return BadRequest(new ProblemDetails
            {
                Title = "Error confirming booking",
                Detail = result.Error,
                Status = StatusCodes.Status400BadRequest
            });
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Cancel a booking
    /// </summary>
    /// <param name="id">Booking ID</param>
    /// <param name="request">Cancellation details</param>
    /// <returns>Cancelled booking</returns>
    [HttpPost("{id}/cancel")]
    [Authorize(Policy = "BookingsCancel")]
    [ProducesResponseType(typeof(BookingDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CancelBooking(Guid id, [FromBody] CancelBookingRequestDto? request)
    {
        var userId = GetCurrentUserId();

        var command = new CancelBookingCommand
        {
            BookingId = id,
            UserId = userId,
            Reason = request?.Reason ?? "User cancellation"
        };

        var result = await _mediator.Send(command);

        if (result.IsFailure)
        {
            if (result.Error?.Contains("not found") == true)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "Booking not found",
                    Detail = result.Error,
                    Status = StatusCodes.Status404NotFound
                });
            }

            return BadRequest(new ProblemDetails
            {
                Title = "Error cancelling booking",
                Detail = result.Error,
                Status = StatusCodes.Status400BadRequest
            });
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Get user's bookings (paginated)
    /// </summary>
    /// <param name="status">Filter by booking status (optional)</param>
    /// <param name="page">Page number (default: 1)</param>
    /// <param name="pageSize">Page size (default: 20, max: 100)</param>
    /// <returns>Paginated list of user's bookings</returns>
    [HttpGet]
    [Authorize(Policy = "BookingsReadOwn")]
    [ProducesResponseType(typeof(PagedResultDto<BookingDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetUserBookings(
        [FromQuery] BookingStatus? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var userId = GetCurrentUserId();

        // Validate pagination
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;
        if (pageSize > 100) pageSize = 100;

        var query = new GetUserBookingsQuery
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
                Title = "Error retrieving bookings",
                Detail = result.Error,
                Status = StatusCodes.Status400BadRequest
            });
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Get a specific booking
    /// </summary>
    /// <param name="id">Booking ID</param>
    /// <returns>Booking details</returns>
    [HttpGet("{id}")]
    [Authorize(Policy = "BookingsReadOwn")]
    [ProducesResponseType(typeof(BookingDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetBooking(Guid id)
    {
        var userId = GetCurrentUserId();

        var query = new GetBookingByIdQuery
        {
            BookingId = id,
            UserId = userId
        };

        var result = await _mediator.Send(query);

        if (result.IsFailure)
        {
            return NotFound(new ProblemDetails
            {
                Title = "Booking not found",
                Detail = result.Error,
                Status = StatusCodes.Status404NotFound
            });
        }

        return Ok(result.Value);
    }
}
