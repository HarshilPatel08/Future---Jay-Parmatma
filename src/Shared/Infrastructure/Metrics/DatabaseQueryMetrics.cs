using Prometheus;

namespace Infrastructure.Metrics;

/// <summary>
/// Metrics for database query performance
/// Tracks query counts, durations, and error rates
/// </summary>
public class DatabaseQueryMetrics
{
    private static readonly Counter QueryCount = Metrics.CreateCounter(
        "db_queries_total",
        "Total number of database queries",
        new[] { "query_type", "status" });

    private static readonly Histogram QueryDuration = Metrics.CreateHistogram(
        "db_query_duration_seconds",
        "Database query duration in seconds",
        new[] { "query_type" });

    private static readonly Counter QueryErrors = Metrics.CreateCounter(
        "db_query_errors_total",
        "Total number of database query errors",
        new[] { "query_type", "error_type" });

    public static void RecordQuery(string queryType, double durationSeconds, bool success)
    {
        QueryCount.WithLabels(queryType, success ? "success" : "error").Inc();
        QueryDuration.WithLabels(queryType).Observe(durationSeconds);
        
        if (!success)
        {
            QueryErrors.WithLabels(queryType, "unknown").Inc();
        }
    }

    public static void RecordQueryError(string queryType, string errorType)
    {
        QueryErrors.WithLabels(queryType, errorType).Inc();
    }
}


