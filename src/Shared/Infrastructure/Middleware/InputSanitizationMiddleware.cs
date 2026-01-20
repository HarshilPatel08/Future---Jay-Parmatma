using System.Text;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Http;

namespace Infrastructure.Middleware;

/// <summary>
/// Middleware to sanitize input to prevent XSS and injection attacks
/// </summary>
public class InputSanitizationMiddleware
{
    private readonly RequestDelegate _next;
    private static readonly Regex[] DangerousPatterns = new[]
    {
        new Regex(@"<script\b[^<]*(?:(?!<\/script>)<[^<]*)*<\/script>", RegexOptions.IgnoreCase),
        new Regex(@"javascript:", RegexOptions.IgnoreCase),
        new Regex(@"on\w+\s*=", RegexOptions.IgnoreCase), // onclick=, onerror=, etc.
        new Regex(@"<iframe\b[^<]*(?:(?!<\/iframe>)<[^<]*)*<\/iframe>", RegexOptions.IgnoreCase),
        new Regex(@"<object\b[^<]*(?:(?!<\/object>)<[^<]*)*<\/object>", RegexOptions.IgnoreCase),
        new Regex(@"<embed\b[^<]*(?:(?!<\/embed>)<[^<]*)*<\/embed>", RegexOptions.IgnoreCase),
    };

    public InputSanitizationMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Only sanitize POST, PUT, PATCH requests
        if (context.Request.Method is "POST" or "PUT" or "PATCH")
        {
            // Enable buffering to read body multiple times
            context.Request.EnableBuffering();

            var originalBody = context.Request.Body;
            try
            {
                using var memStream = new MemoryStream();
                await originalBody.CopyToAsync(memStream);
                memStream.Position = 0;

                var bodyText = await new StreamReader(memStream, Encoding.UTF8).ReadToEndAsync();
                
                // Check for dangerous patterns
                foreach (var pattern in DangerousPatterns)
                {
                    if (pattern.IsMatch(bodyText))
                    {
                        context.Response.StatusCode = StatusCodes.Status400BadRequest;
                        await context.Response.WriteAsync("Invalid input detected. Potentially dangerous content.");
                        return;
                    }
                }

                // Reset body stream
                memStream.Position = 0;
                context.Request.Body = memStream;
            }
            finally
            {
                context.Request.Body = originalBody;
            }
        }

        await _next(context);
    }
}


