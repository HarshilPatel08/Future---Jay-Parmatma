using Prometheus;
using StackExchange.Redis;

namespace Infrastructure.Metrics;

/// <summary>
/// Metrics for Redis distributed locking
/// Tracks lock wait times, acquisition failures, and contention
/// </summary>
public class RedisLockMetrics
{
    private static readonly Histogram LockWaitTime = Metrics.CreateHistogram(
        "redis_lock_wait_seconds",
        "Time spent waiting to acquire Redis lock",
        new[] { "lock_key" });

    private static readonly Counter LockAcquisitions = Metrics.CreateCounter(
        "redis_lock_acquisitions_total",
        "Total number of Redis lock acquisitions",
        new[] { "lock_key", "status" });

    private static readonly Counter LockContention = Metrics.CreateCounter(
        "redis_lock_contention_total",
        "Number of times lock acquisition was blocked by existing lock",
        new[] { "lock_key" });

    private static readonly Gauge ActiveLocks = Metrics.CreateGauge(
        "redis_active_locks",
        "Number of currently active Redis locks",
        new[] { "lock_key" });

    public static void RecordLockWait(string lockKey, double waitTimeSeconds)
    {
        LockWaitTime.WithLabels(lockKey).Observe(waitTimeSeconds);
    }

    public static void RecordLockAcquisition(string lockKey, bool success)
    {
        LockAcquisitions.WithLabels(lockKey, success ? "success" : "failed").Inc();
    }

    public static void RecordLockContention(string lockKey)
    {
        LockContention.WithLabels(lockKey).Inc();
    }

    public static void SetActiveLocks(string lockKey, int count)
    {
        ActiveLocks.WithLabels(lockKey).Set(count);
    }
}


