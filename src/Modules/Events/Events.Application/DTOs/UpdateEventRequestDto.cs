using Events.Domain.Enums;

namespace Events.Application.DTOs;

public class UpdateEventRequestDto
{
    public Guid EventId { get; set; }
    public string? Title { get; set; }
    public string? Description { get; set; }
    public EventCategory? Category { get; set; }
    public LocationDto? Location { get; set; }
    public EventScheduleDto? Schedule { get; set; }
    public int? MaximumAttendees { get; set; }
    public decimal? Price { get; set; }
    public List<string>? Tags { get; set; }
}


