using Events.Application.Commands.ApproveEvent;
using Events.Application.Commands.RejectEvent;
using Events.Application.DTOs;
using Events.Application.Queries.GetPendingEvents;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Events.API.Controllers;

/// <summary>
/// Admin event management endpoints
/// </summary>
[ApiController]
[Route("api/admin/events")]
[Authorize(Policy = "EventsApprove")]
public class AdminEventsController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminEventsController(IMediator mediator)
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
    /// Get events pending approval (paginated)
    /// </summary>
    /// <param name="page">Page number (default: 1)</param>
    /// <param name="pageSize">Page size (default: 20, max: 100)</param>
    /// <returns>Paginated list of pending events</returns>
    [HttpGet("pending")]
    [ProducesResponseType(typeof(PagedResultDto<EventDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetPendingEvents(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        // Validate pagination
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;
        if (pageSize > 100) pageSize = 100;

        var query = new GetPendingEventsQuery
        {
            Page = page,
            PageSize = pageSize
        };

        var result = await _mediator.Send(query);

        if (result.IsFailure)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Error retrieving pending events",
                Detail = result.Error,
                Status = StatusCodes.Status400BadRequest
            });
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Approve an event (changes status from PendingApproval to Approved)
    /// </summary>
    /// <param name="id">Event ID</param>
    /// <param name="request">Approval details (optional admin notes)</param>
    /// <returns>Approved event</returns>
    [HttpPost("{id}/approve")]
    [ProducesResponseType(typeof(EventDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ApproveEvent(Guid id, [FromBody] ApproveEventRequestDto? request)
    {
        var adminId = GetCurrentUserId();

        var command = new ApproveEventCommand
        {
            EventId = id,
            AdminId = adminId,
            AdminNotes = request?.AdminNotes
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
                Title = "Error approving event",
                Detail = result.Error,
                Status = StatusCodes.Status400BadRequest
            });
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Reject an event (changes status from PendingApproval to Draft)
    /// </summary>
    /// <param name="id">Event ID</param>
    /// <param name="request">Rejection details (required reason)</param>
    /// <returns>Rejected event</returns>
    [HttpPost("{id}/reject")]
    [ProducesResponseType(typeof(EventDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RejectEvent(Guid id, [FromBody] RejectEventRequestDto request)
    {
        var adminId = GetCurrentUserId();

        var command = new RejectEventCommand
        {
            EventId = id,
            AdminId = adminId,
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
                Title = "Error rejecting event",
                Detail = result.Error,
                Status = StatusCodes.Status400BadRequest
            });
        }

        return Ok(result.Value);
    }
}

