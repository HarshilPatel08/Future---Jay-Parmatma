using System.Diagnostics;
using System.Text.Json;
using Prometheus;

namespace LoadTests;

/// <summary>
/// Collects performance metrics during load tests
/// Integrates with Prometheus metrics for monitoring
/// </summary>
public class PerformanceMetricsCollector
{
    private readonly Histogram _requestLatency;
    private readonly Counter _requestTotal;
    private readonly Counter _requestErrors;
    private readonly Gauge _activeRequests;
    private readonly Histogram _redisLockWaitTime;
    private readonly Counter _dbQueryCount;

    public PerformanceMetricsCollector()
    {
        _requestLatency = Metrics.CreateHistogram(
            "loadtest_request_latency_seconds",
            "Request latency in seconds",
            new[] { "endpoint", "method", "status_code" });

        _requestTotal = Metrics.CreateCounter(
            "loadtest_requests_total",
            "Total number of requests",
            new[] { "endpoint", "method", "status_code" });

        _requestErrors = Metrics.CreateCounter(
            "loadtest_errors_total",
            "Total number of errors",
            new[] { "endpoint", "error_type" });

        _activeRequests = Metrics.CreateGauge(
            "loadtest_active_requests",
            "Number of active requests",
            new[] { "endpoint" });

        _redisLockWaitTime = Metrics.CreateHistogram(
            "loadtest_redis_lock_wait_seconds",
            "Redis lock wait time in seconds",
            new[] { "lock_key" });

        _dbQueryCount = Metrics.CreateCounter(
            "loadtest_db_queries_total",
            "Total number of database queries",
            new[] { "query_type" });
    }

    public void RecordRequest(
        string endpoint,
        string method,
        int statusCode,
        double latencySeconds)
    {
        _requestLatency
            .WithLabels(endpoint, method, statusCode.ToString())
            .Observe(latencySeconds);

        _requestTotal
            .WithLabels(endpoint, method, statusCode.ToString())
            .Inc();

        if (statusCode >= 400)
        {
            _requestErrors
                .WithLabels(endpoint, statusCode.ToString())
                .Inc();
        }
    }

    public void RecordRedisLockWait(string lockKey, double waitTimeSeconds)
    {
        _redisLockWaitTime
            .WithLabels(lockKey)
            .Observe(waitTimeSeconds);
    }

    public void RecordDbQuery(string queryType)
    {
        _dbQueryCount
            .WithLabels(queryType)
            .Inc();
    }

    public void SetActiveRequests(string endpoint, int count)
    {
        _activeRequests
            .WithLabels(endpoint)
            .Set(count);
    }

    public PerformanceMetricsSnapshot GetSnapshot()
    {
        return new PerformanceMetricsSnapshot
        {
            Timestamp = DateTime.UtcNow,
            // Note: Actual metric values would be retrieved from Prometheus
            // This is a placeholder structure
        };
    }
}

public class PerformanceMetricsSnapshot
{
    public DateTime Timestamp { get; set; }
    public Dictionary<string, double> Metrics { get; set; } = new();
}


