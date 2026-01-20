using Serilog.Core;
using Serilog.Events;
using System.Security.Claims;

namespace Observability.Logging;

/// <summary>
/// Serilog enricher that adds user ID to log events
/// </summary>
public class UserIdEnricher : ILogEventEnricher
{
    private const string UserIdPropertyName = "UserId";
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UserIdEnricher(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
    {
        var userId = GetUserId();
        if (!string.IsNullOrEmpty(userId))
        {
            var property = propertyFactory.CreateProperty(UserIdPropertyName, userId);
            logEvent.AddPropertyIfAbsent(property);
        }
    }

    private string? GetUserId()
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext?.User?.Identity?.IsAuthenticated != true)
            return null;

        return httpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    }
}


