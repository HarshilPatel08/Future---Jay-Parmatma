using Events.Domain.Enums;

namespace Events.Domain.ValueObjects;

/// <summary>
/// Event location value object
/// </summary>
public class Location
{
    public LocationType Type { get; private set; }
    
    // Online properties
    public string? OnlineUrl { get; private set; }
    public string? PlatformName { get; private set; }
    
    // Offline properties
    public string? Address { get; private set; }
    public string? City { get; private set; }
    public string? State { get; private set; }
    public string? Country { get; private set; }
    public string? PostalCode { get; private set; }
    public string? VenueName { get; private set; }

    private Location() { } // EF Core

    private Location(LocationType type)
    {
        Type = type;
    }

    public static Location CreateOnline(string url, string? platformName = null)
    {
        if (string.IsNullOrWhiteSpace(url))
            throw new ArgumentException("Online URL cannot be null or empty.", nameof(url));

        return new Location(LocationType.Online)
        {
            OnlineUrl = url,
            PlatformName = platformName
        };
    }

    public static Location CreateOffline(
        string address,
        string city,
        string country,
        string? state = null,
        string? postalCode = null,
        string? venueName = null)
    {
        if (string.IsNullOrWhiteSpace(address))
            throw new ArgumentException("Address cannot be null or empty.", nameof(address));
        if (string.IsNullOrWhiteSpace(city))
            throw new ArgumentException("City cannot be null or empty.", nameof(city));
        if (string.IsNullOrWhiteSpace(country))
            throw new ArgumentException("Country cannot be null or empty.", nameof(country));

        return new Location(LocationType.Offline)
        {
            Address = address,
            City = city,
            State = state,
            Country = country,
            PostalCode = postalCode,
            VenueName = venueName
        };
    }

    public static Location CreateHybrid(
        string onlineUrl,
        string address,
        string city,
        string country,
        string? platformName = null,
        string? state = null,
        string? postalCode = null,
        string? venueName = null)
    {
        if (string.IsNullOrWhiteSpace(onlineUrl))
            throw new ArgumentException("Online URL cannot be null or empty.", nameof(onlineUrl));
        if (string.IsNullOrWhiteSpace(address))
            throw new ArgumentException("Address cannot be null or empty.", nameof(address));
        if (string.IsNullOrWhiteSpace(city))
            throw new ArgumentException("City cannot be null or empty.", nameof(city));
        if (string.IsNullOrWhiteSpace(country))
            throw new ArgumentException("Country cannot be null or empty.", nameof(country));

        return new Location(LocationType.Hybrid)
        {
            OnlineUrl = onlineUrl,
            PlatformName = platformName,
            Address = address,
            City = city,
            State = state,
            Country = country,
            PostalCode = postalCode,
            VenueName = venueName
        };
    }

    public string GetDisplayString()
    {
        return Type switch
        {
            LocationType.Online => $"Online: {OnlineUrl}",
            LocationType.Offline => $"{VenueName ?? City}, {City}, {Country}",
            LocationType.Hybrid => $"{VenueName ?? City}, {City}, {Country} + Online: {OnlineUrl}",
            _ => "Unknown location"
        };
    }
}


