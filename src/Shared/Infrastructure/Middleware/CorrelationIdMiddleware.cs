using Microsoft.AspNetCore.Http;

namespace Infrastructure.Middleware;

/// <summary>
/// Middleware that adds correlation ID to requests and responses
/// </summary>
public class CorrelationIdMiddleware
{
    private readonly RequestDelegate _next;
    private const string CorrelationIdHeader = "X-Correlation-Id";

    public CorrelationIdMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Try to get correlation ID from request header
        var correlationId = context.Request.Headers[CorrelationIdHeader].FirstOrDefault();

        // If not present, generate a new one
        if (string.IsNullOrEmpty(correlationId))
        {
            correlationId = Guid.NewGuid().ToString();
        }

        // Add to response headers
        context.Response.Headers[CorrelationIdHeader] = correlationId;

        // Add to context items for use in enrichers
        context.Items["CorrelationId"] = correlationId;

        // Add to Activity for distributed tracing
        System.Diagnostics.Activity.Current?.SetTag("correlation.id", correlationId);

        await _next(context);
    }
}

