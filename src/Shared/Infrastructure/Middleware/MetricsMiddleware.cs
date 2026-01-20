using Microsoft.AspNetCore.Http;
using System.Diagnostics;
using Observability.Metrics;

namespace Infrastructure.Middleware;

/// <summary>
/// Middleware that records request metrics
/// </summary>
public class MetricsMiddleware
{
    private readonly RequestDelegate _next;

    public MetricsMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        var method = context.Request.Method;
        var route = context.Request.Path.Value ?? "unknown";

        try
        {
            await _next(context);
        }
        finally
        {
            stopwatch.Stop();
            var statusCode = context.Response.StatusCode.ToString();

            MetricsService.RequestDuration
                .WithLabels(method, route, statusCode)
                .Observe(stopwatch.Elapsed.TotalSeconds);
        }
    }
}

