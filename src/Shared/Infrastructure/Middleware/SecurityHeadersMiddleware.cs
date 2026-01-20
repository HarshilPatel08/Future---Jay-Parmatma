using Microsoft.AspNetCore.Http;

namespace Infrastructure.Middleware;

/// <summary>
/// Middleware to add security headers to all HTTP responses
/// </summary>
public class SecurityHeadersMiddleware
{
    private readonly RequestDelegate _next;
    private readonly SecurityHeadersOptions _options;

    public SecurityHeadersMiddleware(RequestDelegate next, SecurityHeadersOptions options)
    {
        _next = next;
        _options = options;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // HSTS (HTTP Strict Transport Security)
        if (_options.EnableHsts && context.Request.IsHttps)
        {
            var hstsValue = $"max-age={_options.HstsMaxAge}";
            if (_options.HstsIncludeSubDomains)
            {
                hstsValue += "; includeSubDomains";
            }
            if (_options.HstsPreload)
            {
                hstsValue += "; preload";
            }
            context.Response.Headers.Append("Strict-Transport-Security", hstsValue);
        }

        // X-Content-Type-Options
        if (_options.EnableXContentTypeOptions)
        {
            context.Response.Headers.Append("X-Content-Type-Options", "nosniff");
        }

        // X-Frame-Options
        if (_options.EnableXFrameOptions)
        {
            context.Response.Headers.Append("X-Frame-Options", _options.XFrameOptions);
        }

        // X-XSS-Protection (legacy, but still useful)
        if (_options.EnableXXssProtection)
        {
            context.Response.Headers.Append("X-XSS-Protection", "1; mode=block");
        }

        // Referrer-Policy
        if (_options.EnableReferrerPolicy)
        {
            context.Response.Headers.Append("Referrer-Policy", _options.ReferrerPolicy);
        }

        // Permissions-Policy
        if (_options.EnablePermissionsPolicy && !string.IsNullOrEmpty(_options.PermissionsPolicy))
        {
            context.Response.Headers.Append("Permissions-Policy", _options.PermissionsPolicy);
        }

        // Content-Security-Policy
        if (_options.EnableContentSecurityPolicy && !string.IsNullOrEmpty(_options.ContentSecurityPolicy))
        {
            context.Response.Headers.Append("Content-Security-Policy", _options.ContentSecurityPolicy);
        }

        // Remove server header
        if (_options.RemoveServerHeader)
        {
            context.Response.Headers.Remove("Server");
        }

        await _next(context);
    }
}

/// <summary>
/// Options for security headers middleware
/// </summary>
public class SecurityHeadersOptions
{
    public bool EnableHsts { get; set; } = true;
    public int HstsMaxAge { get; set; } = 31536000; // 1 year
    public bool HstsIncludeSubDomains { get; set; } = true;
    public bool HstsPreload { get; set; } = false;

    public bool EnableXContentTypeOptions { get; set; } = true;
    public bool EnableXFrameOptions { get; set; } = true;
    public string XFrameOptions { get; set; } = "DENY"; // DENY, SAMEORIGIN, ALLOW-FROM

    public bool EnableXXssProtection { get; set; } = true;
    public bool EnableReferrerPolicy { get; set; } = true;
    public string ReferrerPolicy { get; set; } = "strict-origin-when-cross-origin";

    public bool EnablePermissionsPolicy { get; set; } = true;
    public string PermissionsPolicy { get; set; } = "geolocation=(), microphone=(), camera=()";

    public bool EnableContentSecurityPolicy { get; set; } = true;
    public string ContentSecurityPolicy { get; set; } = "default-src 'self'; script-src 'self' 'unsafe-inline' 'unsafe-eval'; style-src 'self' 'unsafe-inline'; img-src 'self' data: https:; font-src 'self' data:; connect-src 'self' https://api.stripe.com; frame-src https://js.stripe.com;";

    public bool RemoveServerHeader { get; set; } = true;
}


