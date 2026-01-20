using Events.Application.DTOs;
using MediatR;
using SharedKernel.Common;

namespace Events.Application.Commands.PublishEvent;

public class PublishEventCommand : IRequest<Result<EventDto>>
{
    public Guid EventId { get; set; }
    public Guid OrganizerId { get; set; }
}


