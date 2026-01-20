using Events.Application.DTOs;
using MediatR;
using SharedKernel.Common;

namespace Events.Application.Commands.CreateEvent;

public class CreateEventCommand : IRequest<Result<EventDto>>
{
    public Guid OrganizerId { get; set; }
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public Events.Domain.Enums.EventCategory Category { get; set; }
    public LocationDto Location { get; set; } = null!;
    public EventScheduleDto Schedule { get; set; } = null!;
    public int MaximumAttendees { get; set; }
    public decimal Price { get; set; }
    public List<string>? Tags { get; set; }
}


