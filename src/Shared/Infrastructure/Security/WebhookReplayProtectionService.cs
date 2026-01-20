using StackExchange.Redis;

namespace Infrastructure.Security;

/// <summary>
/// Service to prevent webhook replay attacks by tracking processed event IDs
/// </summary>
public interface IWebhookReplayProtectionService
{
    Task<bool> IsEventProcessedAsync(string eventId, CancellationToken cancellationToken = default);
    Task MarkEventAsProcessedAsync(string eventId, TimeSpan? expiration = null, CancellationToken cancellationToken = default);
}

public class WebhookReplayProtectionService : IWebhookReplayProtectionService
{
    private readonly IConnectionMultiplexer _redis;
    private const string ProcessedEventsKeyPrefix = "webhook:processed:";

    public WebhookReplayProtectionService(IConnectionMultiplexer redis)
    {
        _redis = redis;
    }

    public async Task<bool> IsEventProcessedAsync(string eventId, CancellationToken cancellationToken = default)
    {
        var db = _redis.GetDatabase();
        var key = $"{ProcessedEventsKeyPrefix}{eventId}";
        return await db.KeyExistsAsync(key);
    }

    public async Task MarkEventAsProcessedAsync(string eventId, TimeSpan? expiration = null, CancellationToken cancellationToken = default)
    {
        var db = _redis.GetDatabase();
        var key = $"{ProcessedEventsKeyPrefix}{eventId}";
        
        // Default expiration: 7 days (webhooks should not be replayed after this)
        var expiry = expiration ?? TimeSpan.FromDays(7);
        
        await db.StringSetAsync(key, "processed", expiry);
    }
}


