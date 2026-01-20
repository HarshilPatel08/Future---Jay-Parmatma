using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http;
using Polly;
using Polly.Extensions.Http;

namespace Infrastructure.Resilience;

public static class ResilienceExtensions
{
    /// <summary>
    /// Adds Polly resilience policies for HTTP clients
    /// </summary>
    public static IHttpClientBuilder AddResiliencePolicies(this IHttpClientBuilder builder)
    {
        return builder
            .AddPolicyHandler(GetRetryPolicy())
            .AddPolicyHandler(GetCircuitBreakerPolicy());
    }

    /// <summary>
    /// Retry policy: Retry 3 times with exponential backoff
    /// </summary>
    private static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy()
    {
        return HttpPolicyExtensions
            .HandleTransientHttpError()
            .OrResult(msg => msg.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
            .WaitAndRetryAsync(
                retryCount: 3,
                sleepDurationProvider: retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                onRetry: (outcome, timespan, retryCount, context) =>
                {
                    var logger = context.GetLogger();
                    logger?.LogWarning(
                        "Retry {RetryCount} after {Delay}ms for {RequestUri}",
                        retryCount,
                        timespan.TotalMilliseconds,
                        context.GetRequestUri());
                });
    }

    /// <summary>
    /// Circuit breaker policy: Break circuit after 5 consecutive failures
    /// </summary>
    private static IAsyncPolicy<HttpResponseMessage> GetCircuitBreakerPolicy()
    {
        return HttpPolicyExtensions
            .HandleTransientHttpError()
            .CircuitBreakerAsync(
                handledEventsAllowedBeforeBreaking: 5,
                durationOfBreak: TimeSpan.FromSeconds(30),
                onBreak: (result, duration) =>
                {
                    // Log circuit breaker opened
                },
                onReset: () =>
                {
                    // Log circuit breaker reset
                });
    }

    /// <summary>
    /// Retry policy for async operations (non-HTTP)
    /// </summary>
    public static IAsyncPolicy<T> GetRetryPolicy<T>(int retryCount = 3)
    {
        return Policy<T>
            .Handle<Exception>()
            .WaitAndRetryAsync(
                retryCount,
                retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)));
    }

    /// <summary>
    /// Circuit breaker policy for async operations (non-HTTP)
    /// </summary>
    public static IAsyncPolicy<T> GetCircuitBreakerPolicy<T>(int handledEventsBeforeBreaking = 5, TimeSpan? durationOfBreak = null)
    {
        return Policy<T>
            .Handle<Exception>()
            .CircuitBreakerAsync(
                handledEventsAllowedBeforeBreaking: handledEventsBeforeBreaking,
                durationOfBreak: durationOfBreak ?? TimeSpan.FromSeconds(30));
    }
}


