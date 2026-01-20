using Events.Application.DTOs;
using Events.Application.Queries.GetEventById;
using Events.Application.Queries.GetPublicEvents;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Events.API.Controllers;

/// <summary>
/// Public events endpoints
/// </summary>
[ApiController]
[Route("api/events")]
public class EventsController : ControllerBase
{
    private readonly IMediator _mediator;

    public EventsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Get list of published events with filters
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResultDto<EventListItemDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetEvents(
        [FromQuery] DateTime? startDate,
        [FromQuery] DateTime? endDate,
        [FromQuery] string? city,
        [FromQuery] Events.Domain.Enums.EventCategory? category,
        [FromQuery] string? searchTerm,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        // Validate pagination
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;
        if (pageSize > 100) pageSize = 100;

        var query = new GetPublicEventsQuery
        {
            StartDate = startDate,
            EndDate = endDate,
            City = city,
            Category = category,
            SearchTerm = searchTerm,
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
    /// Get published event by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(EventDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetEventById(Guid id)
    {
        var query = new GetEventByIdQuery
        {
            EventId = id,
            UserId = null // Public access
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
