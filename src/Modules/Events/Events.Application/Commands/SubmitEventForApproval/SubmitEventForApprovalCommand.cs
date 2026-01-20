using Events.Application.DTOs;
using MediatR;
using SharedKernel.Common;

namespace Events.Application.Commands.SubmitEventForApproval;

public class SubmitEventForApprovalCommand : IRequest<Result<EventDto>>
{
    public Guid EventId { get; set; }
    public Guid OrganizerId { get; set; }
}


