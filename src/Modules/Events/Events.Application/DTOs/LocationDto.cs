using Events.Domain.Enums;

namespace Events.Application.DTOs;

public class LocationDto
{
    public LocationType Type { get; set; }
    public string? OnlineUrl { get; set; }
    public string? PlatformName { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? Country { get; set; }
    public string? PostalCode { get; set; }
    public string? VenueName { get; set; }
}


