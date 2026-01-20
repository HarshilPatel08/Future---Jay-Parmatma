using Events.Domain.Enums;

namespace Events.Application.DTOs;

public class CreateEventRequestDto
{
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public EventCategory Category { get; set; }
    public LocationDto Location { get; set; } = null!;
    public EventScheduleDto Schedule { get; set; } = null!;
    public int MaximumAttendees { get; set; }
    public decimal Price { get; set; }
    public List<string>? Tags { get; set; }
}


