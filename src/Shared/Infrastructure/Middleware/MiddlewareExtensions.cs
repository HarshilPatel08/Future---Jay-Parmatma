using Infrastructure.Middleware;
using Infrastructure.Security;
using Infrastructure.Audit;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Serilog;

namespace Infrastructure.Middleware;

public static class MiddlewareExtensions
{
    /// <summary>
    /// Add security headers middleware
    /// </summary>
    public static IApplicationBuilder UseSecurityHeaders(this IApplicationBuilder app, Action<SecurityHeadersOptions>? configure = null)
    {
        var options = new SecurityHeadersOptions();
        configure?.Invoke(options);
        return app.UseMiddleware<SecurityHeadersMiddleware>(options);
    }

    /// <summary>
    /// Add input sanitization middleware
    /// </summary>
    public static IApplicationBuilder UseInputSanitization(this IApplicationBuilder app)
    {
        return app.UseMiddleware<InputSanitizationMiddleware>();
    }

    /// <summary>
    /// Register security services
    /// </summary>
    public static IServiceCollection AddSecurityServices(this IServiceCollection services, Action<SecurityServicesOptions>? configure = null)
    {
        var options = new SecurityServicesOptions();
        configure?.Invoke(options);

        // Brute force protection
        services.AddSingleton<IBruteForceProtectionService>(sp =>
        {
            var redis = sp.GetRequiredService<StackExchange.Redis.IConnectionMultiplexer>();
            return new BruteForceProtectionService(redis, options.BruteForceProtection);
        });

        // Security alerts
        services.AddSingleton<ISecurityAlertsService>(sp =>
        {
            var logger = Log.ForContext<SecurityAlertsService>();
            return new SecurityAlertsService(logger);
        });

        // Webhook replay protection
        services.AddSingleton<IWebhookReplayProtectionService>(sp =>
        {
            var redis = sp.GetRequiredService<StackExchange.Redis.IConnectionMultiplexer>();
            return new WebhookReplayProtectionService(redis);
        });

        return services;
    }

    /// <summary>
    /// Register audit log services
    /// </summary>
    public static IServiceCollection AddAuditLogServices(this IServiceCollection services)
    {
        services.AddScoped<IAdminAuditLogRepository, AdminAuditLogRepository>();
        services.AddScoped<IAdminAuditService, AdminAuditService>();
        services.AddHttpContextAccessor();
        return services;
    }
}

public class SecurityServicesOptions
{
    public BruteForceProtectionOptions BruteForceProtection { get; set; } = new();
}
