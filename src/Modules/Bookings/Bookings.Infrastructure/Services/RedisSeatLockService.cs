using Bookings.Domain.Interfaces;
using Bookings.Domain.ValueObjects;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;
using System.Text.Json;
using Infrastructure.Metrics;
using System.Diagnostics;

namespace Bookings.Infrastructure.Services;

/// <summary>
/// Redis-based seat locking service implementation
/// </summary>
public class RedisSeatLockService : ISeatLockService
{
    private readonly IConnectionMultiplexer _redis;
    private readonly ILogger<RedisSeatLockService> _logger;
    private readonly TimeSpan _defaultLockDuration;
    private const string LockKeyPrefix = "booking:lock";

    public RedisSeatLockService(
        IConnectionMultiplexer redis,
        IConfiguration configuration,
        ILogger<RedisSeatLockService> logger)
    {
        _redis = redis;
        _logger = logger;
        
        var lockMinutes = int.Parse(configuration["Booking:SeatLockDurationMinutes"] ?? "15");
        _defaultLockDuration = TimeSpan.FromMinutes(lockMinutes);
    }

    public async Task<bool> LockSeatsAsync(Guid eventId, List<Seat> seats, TimeSpan lockDuration, CancellationToken cancellationToken = default)
    {
        if (seats == null || seats.Count == 0)
            return true;

        var database = _redis.GetDatabase();
        var lockDurationSeconds = (int)lockDuration.TotalSeconds;
        var stopwatch = Stopwatch.StartNew();

        try
        {
            // Use Redis transaction to lock all seats atomically
            var transaction = database.CreateTransaction();

            // Prepare all lock operations
            var lockTasks = seats.Select(seat =>
            {
                var key = GetLockKey(eventId, seat);
                return transaction.StringSetAsync(key, JsonSerializer.Serialize(new { LockedAt = DateTime.UtcNow }), lockDurationSeconds, When.NotExists);
            }).ToList();

            // Execute transaction
            var committed = await transaction.ExecuteAsync();
            stopwatch.Stop();

            // Record metrics
            var lockKey = $"event:{eventId}";
            RedisLockMetrics.RecordLockWait(lockKey, stopwatch.Elapsed.TotalSeconds);

            if (!committed)
            {
                _logger.LogWarning("Failed to lock seats atomically for event {EventId}", eventId);
                RedisLockMetrics.RecordLockContention(lockKey);
                RedisLockMetrics.RecordLockAcquisition(lockKey, false);
                return false;
            }

            // Check if all locks were acquired
            var allLocked = lockTasks.All(task => task.Result);
            
            if (!allLocked)
            {
                // Unlock any seats that were locked
                await UnlockSeatsAsync(eventId, seats, cancellationToken);
                _logger.LogWarning("Some seats were already locked for event {EventId}", eventId);
                RedisLockMetrics.RecordLockContention(lockKey);
                RedisLockMetrics.RecordLockAcquisition(lockKey, false);
                return false;
            }

            RedisLockMetrics.RecordLockAcquisition(lockKey, true);
            RedisLockMetrics.SetActiveLocks(lockKey, seats.Count);
            _logger.LogDebug("Successfully locked {Count} seats for event {EventId}", seats.Count, eventId);
            return true;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            var lockKey = $"event:{eventId}";
            RedisLockMetrics.RecordLockWait(lockKey, stopwatch.Elapsed.TotalSeconds);
            RedisLockMetrics.RecordLockAcquisition(lockKey, false);
            _logger.LogError(ex, "Error locking seats for event {EventId}", eventId);
            // Unlock any seats that might have been locked
            await UnlockSeatsAsync(eventId, seats, cancellationToken);
            return false;
        }
    }

    public async Task UnlockSeatsAsync(Guid eventId, List<Seat> seats, CancellationToken cancellationToken = default)
    {
        if (seats == null || seats.Count == 0)
            return;

        var database = _redis.GetDatabase();

        try
        {
            var keys = seats.Select(seat => (RedisKey)GetLockKey(eventId, seat)).ToArray();
            await database.KeyDeleteAsync(keys);

            _logger.LogDebug("Unlocked {Count} seats for event {EventId}", seats.Count, eventId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error unlocking seats for event {EventId}", eventId);
            // Don't throw - unlocking is best effort
        }
    }

    public async Task<bool> IsSeatLockedAsync(Guid eventId, Seat seat, CancellationToken cancellationToken = default)
    {
        var database = _redis.GetDatabase();
        var key = GetLockKey(eventId, seat);

        try
        {
            return await database.KeyExistsAsync(key);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking seat lock for event {EventId}, seat {Seat}", eventId, seat);
            // On error, assume seat is locked to be safe
            return true;
        }
    }

    public async Task<bool> ExtendLockAsync(Guid eventId, List<Seat> seats, TimeSpan additionalTime, CancellationToken cancellationToken = default)
    {
        if (seats == null || seats.Count == 0)
            return true;

        var database = _redis.GetDatabase();
        var additionalSeconds = (int)additionalTime.TotalSeconds;

        try
        {
            var extendTasks = seats.Select(async seat =>
            {
                var key = GetLockKey(eventId, seat);
                var exists = await database.KeyExistsAsync(key);
                if (exists)
                {
                    await database.KeyExpireAsync(key, additionalSeconds);
                    return true;
                }
                return false;
            }).ToList();

            var results = await Task.WhenAll(extendTasks);
            var allExtended = results.All(r => r);

            _logger.LogDebug("Extended lock for {Count} seats for event {EventId}", seats.Count, eventId);
            return allExtended;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error extending seat locks for event {EventId}", eventId);
            return false;
        }
    }

    private static string GetLockKey(Guid eventId, Seat seat)
    {
        return $"{LockKeyPrefix}:{eventId}:{seat.Row}:{seat.Number}";
    }
}

