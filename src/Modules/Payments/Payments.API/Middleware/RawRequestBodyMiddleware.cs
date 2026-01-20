namespace Payments.API.Middleware;

/// <summary>
/// Middleware to enable reading raw request body for webhook signature verification
/// </summary>
public class RawRequestBodyMiddleware
{
    private readonly RequestDelegate _next;

    public RawRequestBodyMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Only enable buffering for webhook endpoints
        if (context.Request.Path.StartsWithSegments("/api/webhooks"))
        {
            context.Request.EnableBuffering();
        }

        await _next(context);
    }
}


