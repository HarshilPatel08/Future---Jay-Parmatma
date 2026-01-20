using Events.Application.DTOs;
using MediatR;
using SharedKernel.Common;

namespace Events.Application.Queries.GetPendingEvents;

public class GetPendingEventsQuery : IRequest<Result<PagedResultDto<EventDto>>>
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

