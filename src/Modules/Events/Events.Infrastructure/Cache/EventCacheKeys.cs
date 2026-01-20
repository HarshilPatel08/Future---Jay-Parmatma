using Events.Domain.Enums;

namespace Events.Infrastructure.Cache;

/// <summary>
/// Cache key generator for Events module
/// </summary>
public static class EventCacheKeys
{
    private const string PublicEventsPrefix = "events:public";
    private const string PublicListPrefix = $"{PublicEventsPrefix}:list";

    /// <summary>
    /// Generate cache key for public events list query
    /// </summary>
    public static string GetPublicEventsListKey(
        DateTime? startDate = null,
        DateTime? endDate = null,
        string? city = null,
        EventCategory? category = null,
        string? searchTerm = null,
        int page = 1,
        int pageSize = 20)
    {
        var parts = new List<string> { PublicListPrefix };

        if (startDate.HasValue)
            parts.Add($"startDate:{startDate.Value:yyyy-MM-ddTHH:mm:ssZ}");

        if (endDate.HasValue)
            parts.Add($"endDate:{endDate.Value:yyyy-MM-ddTHH:mm:ssZ}");

        if (!string.IsNullOrWhiteSpace(city))
            parts.Add($"city:{city.ToLowerInvariant()}");

        if (category.HasValue)
            parts.Add($"category:{category.Value}");

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            // Hash search term to keep key manageable
            var searchHash = searchTerm.GetHashCode();
            parts.Add($"search:{searchHash}");
        }

        parts.Add($"page:{page}");
        parts.Add($"pageSize:{pageSize}");

        return string.Join(":", parts);
    }

    /// <summary>
    /// Generate cache key for single public event
    /// </summary>
    public static string GetPublicEventKey(Guid eventId)
    {
        return $"{PublicEventsPrefix}:{eventId}";
    }

    /// <summary>
    /// Get pattern for all public events list caches
    /// </summary>
    public static string GetPublicEventsListPattern()
    {
        return $"{PublicListPrefix}:*";
    }

    /// <summary>
    /// Get pattern for all public event caches
    /// </summary>
    public static string GetPublicEventsPattern()
    {
        return $"{PublicEventsPrefix}:*";
    }
}


