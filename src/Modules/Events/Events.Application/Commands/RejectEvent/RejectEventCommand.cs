using Events.Application.DTOs;
using MediatR;
using SharedKernel.Common;

namespace Events.Application.Commands.RejectEvent;

public class RejectEventCommand : IRequest<Result<EventDto>>
{
    public Guid EventId { get; set; }
    public Guid AdminId { get; set; }
    public string Reason { get; set; } = null!;
}


