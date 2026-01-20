using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Notifications.Application.Commands.MarkNotificationRead;
using Notifications.Application.DTOs;
using Notifications.Application.Queries.GetUserNotifications;
using Notifications.Domain.Enums;
using System.Security.Claims;

namespace Notifications.API.Controllers;

/// <summary>
/// Notifications management endpoints
/// </summary>
[ApiController]
[Route("api/notifications")]
[Authorize]
public class NotificationsController : ControllerBase
{
    private readonly IMediator _mediator;

    public NotificationsController(IMediator mediator)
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
    /// Get current user's notifications (paginated)
    /// </summary>
    /// <param name="type">Filter by notification type (Email, InApp) - optional</param>
    /// <param name="isRead">Filter by read status - optional</param>
    /// <param name="page">Page number (default: 1)</param>
    /// <param name="pageSize">Page size (default: 20, max: 100)</param>
    /// <returns>Paginated list of notifications</returns>
    [HttpGet("my")]
    [ProducesResponseType(typeof(PagedResultDto<NotificationDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetMyNotifications(
        [FromQuery] string? type,
        [FromQuery] bool? isRead,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var userId = GetCurrentUserId();

        // Validate pagination
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;
        if (pageSize > 100) pageSize = 100;

        // Parse type filter
        NotificationType? typeFilter = null;
        if (!string.IsNullOrEmpty(type) && Enum.TryParse<NotificationType>(type, ignoreCase: true, out var parsedType))
        {
            typeFilter = parsedType;
        }

        var query = new GetUserNotificationsQuery
        {
            UserId = userId,
            TypeFilter = typeFilter,
            IsReadFilter = isRead,
            Page = page,
            PageSize = pageSize
        };

        var result = await _mediator.Send(query);

        if (result.IsFailure)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Error retrieving notifications",
                Detail = result.Error,
                Status = StatusCodes.Status400BadRequest
            });
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Mark a notification as read
    /// </summary>
    /// <param name="id">Notification ID</param>
    /// <returns>Updated notification</returns>
    [HttpPost("{id}/read")]
    [ProducesResponseType(typeof(NotificationDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> MarkNotificationAsRead(Guid id)
    {
        var userId = GetCurrentUserId();

        var command = new MarkNotificationReadCommand
        {
            NotificationId = id,
            UserId = userId
        };

        var result = await _mediator.Send(command);

        if (result.IsFailure)
        {
            return NotFound(new ProblemDetails
            {
                Title = "Notification not found",
                Detail = result.Error,
                Status = StatusCodes.Status404NotFound
            });
        }

        return Ok(result.Value);
    }
}
