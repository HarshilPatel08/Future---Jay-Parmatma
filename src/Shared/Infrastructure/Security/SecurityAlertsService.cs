using Serilog;

namespace Infrastructure.Security;

/// <summary>
/// Service for sending security alerts
/// </summary>
public interface ISecurityAlertsService
{
    Task SendAlertAsync(string alertType, string message, object? context = null, CancellationToken cancellationToken = default);
}

public class SecurityAlertsService : ISecurityAlertsService
{
    private readonly ILogger _logger;

    public SecurityAlertsService(ILogger logger)
    {
        _logger = logger;
    }

    public Task SendAlertAsync(string alertType, string message, object? context = null, CancellationToken cancellationToken = default)
    {
        _logger.Warning(
            "SECURITY_ALERT: {AlertType} - {Message}",
            alertType,
            message);

        if (context != null)
        {
            _logger.Warning("SECURITY_ALERT_CONTEXT: {@Context}", context);
        }

        // In production, this would send to:
        // - Email/SMS alerts
        // - Slack/Discord webhooks
        // - Security Information and Event Management (SIEM) system
        // - PagerDuty/OpsGenie for critical alerts

        return Task.CompletedTask;
    }
}


