using Bookings.Application.DTOs;
using Bookings.Application.Queries.GetEventBookings;
using Bookings.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Bookings.API.Controllers;

/// <summary>
/// Event bookings endpoints (for organizers/admins)
/// </summary>
[ApiController]
[Route("api/events/{eventId}/bookings")]
[Authorize(Policy = "BookingsReadAll")]
public class EventBookingsController : ControllerBase
{
    private readonly IMediator _mediator;

    public EventBookingsController(IMediator mediator)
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
    /// Get bookings for an event (organizer/admin only)
    /// </summary>
    /// <param name="eventId">Event ID</param>
    /// <param name="status">Filter by booking status (optional)</param>
    /// <param name="page">Page number (default: 1)</param>
    /// <param name="pageSize">Page size (default: 20, max: 100)</param>
    /// <returns>Paginated list of event bookings</returns>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResultDto<BookingDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetEventBookings(
        Guid eventId,
        [FromQuery] BookingStatus? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var userId = GetCurrentUserId();

        // Validate pagination
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;
        if (pageSize > 100) pageSize = 100;

        var query = new GetEventBookingsQuery
        {
            EventId = eventId,
            UserId = userId,
            StatusFilter = status,
            Page = page,
            PageSize = pageSize
        };

        var result = await _mediator.Send(query);

        if (result.IsFailure)
        {
            if (result.Error?.Contains("permissions") == true || result.Error?.Contains("organizer") == true)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "Event not found or insufficient permissions",
                    Detail = result.Error,
                    Status = StatusCodes.Status404NotFound
                });
            }

            return BadRequest(new ProblemDetails
            {
                Title = "Error retrieving event bookings",
                Detail = result.Error,
                Status = StatusCodes.Status400BadRequest
            });
        }

        return Ok(result.Value);
    }
}


