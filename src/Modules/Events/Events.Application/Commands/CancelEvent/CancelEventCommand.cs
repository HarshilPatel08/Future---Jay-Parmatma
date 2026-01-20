using Events.Application.DTOs;
using MediatR;
using SharedKernel.Common;

namespace Events.Application.Commands.CancelEvent;

public class CancelEventCommand : IRequest<Result<EventDto>>
{
    public Guid EventId { get; set; }
    public Guid UserId { get; set; }
    public string Reason { get; set; } = null!;
}


