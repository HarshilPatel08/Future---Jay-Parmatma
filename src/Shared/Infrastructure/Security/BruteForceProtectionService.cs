using StackExchange.Redis;
using System.Text.Json;

namespace Infrastructure.Security;

/// <summary>
/// Service for brute-force protection using Redis
/// </summary>
public interface IBruteForceProtectionService
{
    Task<bool> IsAccountLockedAsync(string identifier, CancellationToken cancellationToken = default);
    Task RecordFailedAttemptAsync(string identifier, CancellationToken cancellationToken = default);
    Task RecordSuccessfulAttemptAsync(string identifier, CancellationToken cancellationToken = default);
    Task<int> GetFailedAttemptCountAsync(string identifier, CancellationToken cancellationToken = default);
}

public class BruteForceProtectionService : IBruteForceProtectionService
{
    private readonly IConnectionMultiplexer _redis;
    private readonly BruteForceProtectionOptions _options;
    private const string FailedAttemptsKeyPrefix = "bruteforce:failed:";
    private const string LockedKeyPrefix = "bruteforce:locked:";

    public BruteForceProtectionService(
        IConnectionMultiplexer redis,
        BruteForceProtectionOptions options)
    {
        _redis = redis;
        _options = options;
    }

    public async Task<bool> IsAccountLockedAsync(string identifier, CancellationToken cancellationToken = default)
    {
        var db = _redis.GetDatabase();
        var lockedKey = $"{LockedKeyPrefix}{identifier}";
        var isLocked = await db.KeyExistsAsync(lockedKey);
        return isLocked;
    }

    public async Task RecordFailedAttemptAsync(string identifier, CancellationToken cancellationToken = default)
    {
        var db = _redis.GetDatabase();
        var failedKey = $"{FailedAttemptsKeyPrefix}{identifier}";
        
        var currentCount = await db.StringIncrementAsync(failedKey);
        
        // Set expiration
        await db.KeyExpireAsync(failedKey, TimeSpan.FromMinutes(_options.WindowMinutes));

        // Check if threshold exceeded
        if (currentCount >= _options.MaxFailedAttempts)
        {
            var lockedKey = $"{LockedKeyPrefix}{identifier}";
            await db.StringSetAsync(lockedKey, "locked", TimeSpan.FromMinutes(_options.LockoutDurationMinutes));
            
            // Log security alert
            // This would be injected via DI in real implementation
        }
    }

    public async Task RecordSuccessfulAttemptAsync(string identifier, CancellationToken cancellationToken = default)
    {
        var db = _redis.GetDatabase();
        var failedKey = $"{FailedAttemptsKeyPrefix}{identifier}";
        var lockedKey = $"{LockedKeyPrefix}{identifier}";
        
        // Clear failed attempts and lock status
        await db.KeyDeleteAsync(failedKey);
        await db.KeyDeleteAsync(lockedKey);
    }

    public async Task<int> GetFailedAttemptCountAsync(string identifier, CancellationToken cancellationToken = default)
    {
        var db = _redis.GetDatabase();
        var failedKey = $"{FailedAttemptsKeyPrefix}{identifier}";
        var count = await db.StringGetAsync(failedKey);
        return count.HasValue ? (int)count : 0;
    }
}

public class BruteForceProtectionOptions
{
    public int MaxFailedAttempts { get; set; } = 5;
    public int WindowMinutes { get; set; } = 15; // Time window for counting attempts
    public int LockoutDurationMinutes { get; set; } = 30; // How long account is locked
}


