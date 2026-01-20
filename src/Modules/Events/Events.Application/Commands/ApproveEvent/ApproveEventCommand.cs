using Events.Application.DTOs;
using MediatR;
using SharedKernel.Common;

namespace Events.Application.Commands.ApproveEvent;

public class ApproveEventCommand : IRequest<Result<EventDto>>
{
    public Guid EventId { get; set; }
    public Guid AdminId { get; set; }
    public string? AdminNotes { get; set; }
}


