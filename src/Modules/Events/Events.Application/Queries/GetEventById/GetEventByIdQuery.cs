using Events.Application.DTOs;
using MediatR;
using SharedKernel.Common;

namespace Events.Application.Queries.GetEventById;

public class GetEventByIdQuery : IRequest<Result<EventDto>>
{
    public Guid EventId { get; set; }
    public Guid? UserId { get; set; } // Optional - for permission checks
}


