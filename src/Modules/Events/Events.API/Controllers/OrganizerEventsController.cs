using Events.Application.Commands.CancelEvent;
using Events.Application.Commands.CreateEvent;
using Events.Application.Commands.SubmitEventForApproval;
using Events.Application.Commands.UpdateEvent;
using Events.Application.DTOs;
using Events.Application.Queries.GetEventsByOrganizer;
using Events.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Events.API.Controllers;

/// <summary>
/// Organizer event management endpoints
/// </summary>
[ApiController]
[Route("api/organizer/events")]
[Authorize]
public class OrganizerEventsController : ControllerBase
{
    private readonly IMediator _mediator;

    public OrganizerEventsController(IMediator mediator)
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
    /// Create a new event
    /// </summary>
    [HttpPost]
    [Authorize(Policy = "EventsCreate")]
    [ProducesResponseType(typeof(EventDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateEvent([FromBody] CreateEventRequestDto request)
    {
        var organizerId = GetCurrentUserId();

        var command = new CreateEventCommand
        {
            OrganizerId = organizerId,
            Title = request.Title,
            Description = request.Description,
            Category = request.Category,
            Location = request.Location,
            Schedule = request.Schedule,
            MaximumAttendees = request.MaximumAttendees,
            Price = request.Price,
            Tags = request.Tags
        };

        var result = await _mediator.Send(command);

        if (result.IsFailure)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Error creating event",
                Detail = result.Error,
                Status = StatusCodes.Status400BadRequest
            });
        }

        return CreatedAtAction(
            nameof(GetEvent),
            new { id = result.Value!.Id },
            result.Value);
    }

    /// <summary>
    /// Update an event (only Draft or PendingApproval status)
    /// </summary>
    /// <param name="id">Event ID</param>
    /// <param name="request">Event update details</param>
    /// <returns>Updated event</returns>
    [HttpPut("{id}")]
    [Authorize(Policy = "EventsUpdate")]
    [ProducesResponseType(typeof(EventDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateEvent(Guid id, [FromBody] UpdateEventRequestDto request)
    {
        var organizerId = GetCurrentUserId();

        var command = new UpdateEventCommand
        {
            EventId = id,
            OrganizerId = organizerId,
            Title = request.Title,
            Description = request.Description,
            Category = request.Category,
            Location = request.Location,
            Schedule = request.Schedule,
            MaximumAttendees = request.MaximumAttendees,
            Price = request.Price,
            Tags = request.Tags
        };

        var result = await _mediator.Send(command);

        if (result.IsFailure)
        {
            if (result.Error?.Contains("not found") == true)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "Event not found",
                    Detail = result.Error,
                    Status = StatusCodes.Status404NotFound
                });
            }

            return BadRequest(new ProblemDetails
            {
                Title = "Error updating event",
                Detail = result.Error,
                Status = StatusCodes.Status400BadRequest
            });
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Submit event for approval (changes status from Draft to PendingApproval)
    /// </summary>
    /// <param name="id">Event ID</param>
    /// <returns>Updated event</returns>
    [HttpPost("{id}/submit")]
    [Authorize(Policy = "EventsUpdate")]
    [ProducesResponseType(typeof(EventDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SubmitForApproval(Guid id)
    {
        var organizerId = GetCurrentUserId();

        var command = new SubmitEventForApprovalCommand
        {
            EventId = id,
            OrganizerId = organizerId
        };

        var result = await _mediator.Send(command);

        if (result.IsFailure)
        {
            if (result.Error?.Contains("not found") == true)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "Event not found",
                    Detail = result.Error,
                    Status = StatusCodes.Status404NotFound
                });
            }

            return BadRequest(new ProblemDetails
            {
                Title = "Error submitting event",
                Detail = result.Error,
                Status = StatusCodes.Status400BadRequest
            });
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Cancel an event (only Approved or Published status)
    /// </summary>
    /// <param name="id">Event ID</param>
    /// <param name="request">Cancellation reason</param>
    /// <returns>Cancelled event</returns>
    [HttpPost("{id}/cancel")]
    [Authorize(Policy = "EventsUpdate")]
    [ProducesResponseType(typeof(EventDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CancelEvent(Guid id, [FromBody] CancelEventRequestDto request)
    {
        var organizerId = GetCurrentUserId();

        var command = new CancelEventCommand
        {
            EventId = id,
            UserId = organizerId,
            Reason = request.Reason
        };

        var result = await _mediator.Send(command);

        if (result.IsFailure)
        {
            if (result.Error?.Contains("not found") == true)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "Event not found",
                    Detail = result.Error,
                    Status = StatusCodes.Status404NotFound
                });
            }

            return BadRequest(new ProblemDetails
            {
                Title = "Error cancelling event",
                Detail = result.Error,
                Status = StatusCodes.Status400BadRequest
            });
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Get organizer's events (paginated)
    /// </summary>
    /// <param name="status">Filter by event status (optional)</param>
    /// <param name="page">Page number (default: 1)</param>
    /// <param name="pageSize">Page size (default: 20, max: 100)</param>
    [HttpGet]
    [Authorize(Policy = "EventsCreate")] // Organizers who can create can view their own
    [ProducesResponseType(typeof(PagedResultDto<EventListItemDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetOrganizerEvents(
        [FromQuery] EventStatus? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var organizerId = GetCurrentUserId();

        // Validate pagination
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;
        if (pageSize > 100) pageSize = 100;

        var query = new GetEventsByOrganizerQuery
        {
            OrganizerId = organizerId,
            StatusFilter = status,
            Page = page,
            PageSize = pageSize
        };

        var result = await _mediator.Send(query);

        if (result.IsFailure)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Error retrieving events",
                Detail = result.Error,
                Status = StatusCodes.Status400BadRequest
            });
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Get a specific event (organizer's own or published events)
    /// </summary>
    /// <param name="id">Event ID</param>
    /// <returns>Event details</returns>
    [HttpGet("{id}")]
    [Authorize(Policy = "EventsCreate")]
    [ProducesResponseType(typeof(EventDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetEvent(Guid id)
    {
        var organizerId = GetCurrentUserId();

        var query = new Events.Application.Queries.GetEventById.GetEventByIdQuery
        {
            EventId = id,
            UserId = organizerId
        };

        var result = await _mediator.Send(query);

        if (result.IsFailure)
        {
            return NotFound(new ProblemDetails
            {
                Title = "Event not found",
                Detail = result.Error,
                Status = StatusCodes.Status404NotFound
            });
        }

        return Ok(result.Value);
    }
}

