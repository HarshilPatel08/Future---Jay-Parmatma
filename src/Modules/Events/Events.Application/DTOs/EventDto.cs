using Events.Domain.Enums;

namespace Events.Application.DTOs;

public class EventDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public EventCategory Category { get; set; }
    public List<string> Tags { get; set; } = new();
    public Guid OrganizerId { get; set; }
    public LocationDto Location { get; set; } = null!;
    public EventScheduleDto Schedule { get; set; } = null!;
    public EventStatus Status { get; set; }
    public int MaximumAttendees { get; set; }
    public int CurrentBookings { get; set; }
    public int AvailableSpots { get; set; }
    public decimal Price { get; set; }
    public DateTime? PublishedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}


