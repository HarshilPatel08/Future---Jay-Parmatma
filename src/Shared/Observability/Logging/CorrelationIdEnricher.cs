using Serilog.Core;
using Serilog.Events;

namespace Observability.Logging;

/// <summary>
/// Serilog enricher that adds correlation ID to log events
/// </summary>
public class CorrelationIdEnricher : ILogEventEnricher
{
    private const string CorrelationIdPropertyName = "CorrelationId";
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CorrelationIdEnricher(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
    {
        var correlationId = GetCorrelationId();
        if (!string.IsNullOrEmpty(correlationId))
        {
            var property = propertyFactory.CreateProperty(CorrelationIdPropertyName, correlationId);
            logEvent.AddPropertyIfAbsent(property);
        }
    }

    private string? GetCorrelationId()
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext == null)
            return null;

        // Try to get from request headers first
        if (httpContext.Request.Headers.TryGetValue("X-Correlation-Id", out var correlationId))
        {
            return correlationId.ToString();
        }

        // Try to get from response headers (set by middleware)
        if (httpContext.Response.Headers.TryGetValue("X-Correlation-Id", out correlationId))
        {
            return correlationId.ToString();
        }

        // Try to get from items (set by middleware)
        if (httpContext.Items.TryGetValue("CorrelationId", out var item) && item is string id)
        {
            return id;
        }

        return null;
    }
}


