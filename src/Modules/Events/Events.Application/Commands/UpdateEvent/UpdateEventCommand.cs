using Events.Application.DTOs;
using MediatR;
using SharedKernel.Common;

namespace Events.Application.Commands.UpdateEvent;

public class UpdateEventCommand : IRequest<Result<EventDto>>
{
    public Guid EventId { get; set; }
    public Guid OrganizerId { get; set; }
    public string? Title { get; set; }
    public string? Description { get; set; }
    public Events.Domain.Enums.EventCategory? Category { get; set; }
    public LocationDto? Location { get; set; }
    public EventScheduleDto? Schedule { get; set; }
    public int? MaximumAttendees { get; set; }
    public decimal? Price { get; set; }
    public List<string>? Tags { get; set; }
}


