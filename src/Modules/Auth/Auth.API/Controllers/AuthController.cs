using Auth.Application.Commands.Login;
using Auth.Application.Commands.Logout;
using Auth.Application.Commands.RefreshToken;
using Auth.Application.Commands.Register;
using Auth.Application.DTOs;
using Auth.Application.Queries.GetUserPermissions;
using Auth.Application.Queries.GetUserRoles;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.RateLimiting;
using System.Security.Claims;

namespace Auth.API.Controllers;

/// <summary>
/// Authentication and authorization endpoints
/// </summary>
[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Register a new user
    /// </summary>
    [HttpPost("register")]
    [ProducesResponseType(typeof(RegisterResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register([FromBody] RegisterRequestDto request)
    {
        var command = new RegisterCommand
        {
            Email = request.Email,
            Password = request.Password,
            ConfirmPassword = request.ConfirmPassword
        };

        var result = await _mediator.Send(command);

        if (result.IsFailure)
        {
            return BadRequest(new { error = result.Error });
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Login user
    /// </summary>
    [HttpPost("login")]
    [EnableRateLimiting("LoginEndpoints")]
    [ProducesResponseType(typeof(LoginResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
    {
        var command = new LoginCommand
        {
            Email = request.Email,
            Password = request.Password
        };

        var result = await _mediator.Send(command);

        if (result.IsFailure)
        {
            return Unauthorized(new { error = result.Error });
        }

        // Set refresh token as HttpOnly cookie
        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = DateTime.UtcNow.AddDays(7)
        };

        Response.Cookies.Append("refreshToken", result.Value!.RefreshToken, cookieOptions);

        return Ok(new
        {
            accessToken = result.Value.AccessToken,
            expiresIn = result.Value.ExpiresIn,
            user = result.Value.User
        });
    }

    /// <summary>
    /// Refresh access token
    /// </summary>
    [HttpPost("refresh")]
    [ProducesResponseType(typeof(RefreshTokenResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequestDto? request)
    {
        // Try to get refresh token from cookie first, then from body
        var refreshToken = request?.RefreshToken ?? Request.Cookies["refreshToken"];

        if (string.IsNullOrEmpty(refreshToken))
        {
            return Unauthorized(new { error = "Refresh token is required." });
        }

        var command = new RefreshTokenCommand
        {
            RefreshToken = refreshToken
        };

        var result = await _mediator.Send(command);

        if (result.IsFailure)
        {
            return Unauthorized(new { error = result.Error });
        }

        // Set new refresh token as HttpOnly cookie
        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = DateTime.UtcNow.AddDays(7)
        };

        Response.Cookies.Append("refreshToken", result.Value!.RefreshToken, cookieOptions);

        return Ok(new
        {
            accessToken = result.Value.AccessToken,
            expiresIn = result.Value.ExpiresIn
        });
    }

    /// <summary>
    /// Logout user
    /// </summary>
    [HttpPost("logout")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Logout([FromBody] LogoutRequestDto? request)
    {
        var refreshToken = request?.RefreshToken ?? Request.Cookies["refreshToken"];

        if (!string.IsNullOrEmpty(refreshToken))
        {
            var command = new LogoutCommand
            {
                RefreshToken = refreshToken
            };

            await _mediator.Send(command);
        }

        // Clear refresh token cookie
        Response.Cookies.Delete("refreshToken");

        return Ok(new { message = "Logged out successfully" });
    }

    /// <summary>
    /// Get current user information
    /// </summary>
    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetCurrentUser()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized();
        }

        var rolesQuery = new GetUserRolesQuery { UserId = userId };
        var permissionsQuery = new GetUserPermissionsQuery { UserId = userId };

        var rolesResult = await _mediator.Send(rolesQuery);
        var permissionsResult = await _mediator.Send(permissionsQuery);

        var userDto = new UserDto
        {
            Id = userId,
            Email = User.FindFirst(ClaimTypes.Email)?.Value ?? "",
            EmailVerified = false, // Could be added as claim
            Roles = rolesResult.IsSuccess ? rolesResult.Value ?? new List<string>() : new List<string>(),
            Permissions = permissionsResult.IsSuccess ? permissionsResult.Value ?? new List<string>() : new List<string>()
        };

        return Ok(userDto);
    }

    /// <summary>
    /// Test endpoint - requires events.approve permission
    /// </summary>
    [HttpGet("test/events-approve")]
    [Authorize(Policy = "EventsApprove")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult TestEventsApprove()
    {
        return Ok(new { message = "You have events.approve permission" });
    }

    /// <summary>
    /// Test endpoint - requires organizers.verify permission
    /// </summary>
    [HttpGet("test/organizers-verify")]
    [Authorize(Policy = "OrganizersVerify")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult TestOrganizersVerify()
    {
        return Ok(new { message = "You have organizers.verify permission" });
    }
}
