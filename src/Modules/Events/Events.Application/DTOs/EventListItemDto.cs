using Events.Domain.Enums;

namespace Events.Application.DTOs;

public class EventListItemDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = null!;
    public EventCategory Category { get; set; }
    public LocationDto Location { get; set; } = null!;
    public EventScheduleDto Schedule { get; set; } = null!;
    public EventStatus Status { get; set; }
    public int AvailableSpots { get; set; }
    public decimal Price { get; set; }
    public string? City { get; set; }
}


