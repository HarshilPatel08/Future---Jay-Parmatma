using Microsoft.Extensions.Diagnostics.HealthChecks;
using Stripe;

namespace Infrastructure.HealthChecks;

/// <summary>
/// Health check for Stripe API connectivity
/// </summary>
public class StripeHealthCheck : IHealthCheck
{
    private readonly string _apiKey;

    public StripeHealthCheck(string apiKey)
    {
        _apiKey = apiKey;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrEmpty(_apiKey))
            {
                return HealthCheckResult.Degraded("Stripe API key not configured");
            }

            // Simple API call to verify connectivity
            var service = new BalanceService();
            await service.GetAsync(cancellationToken: cancellationToken);

            return HealthCheckResult.Healthy("Stripe API is available");
        }
        catch (StripeException ex)
        {
            return HealthCheckResult.Unhealthy("Stripe API is unavailable", ex);
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Degraded("Stripe health check failed", ex);
        }
    }
}


