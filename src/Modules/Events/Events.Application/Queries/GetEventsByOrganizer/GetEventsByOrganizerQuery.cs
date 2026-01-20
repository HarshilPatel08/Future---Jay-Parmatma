using Events.Application.DTOs;
using Events.Domain.Enums;
using MediatR;
using SharedKernel.Common;

namespace Events.Application.Queries.GetEventsByOrganizer;

public class GetEventsByOrganizerQuery : IRequest<Result<PagedResultDto<EventListItemDto>>>
{
    public Guid OrganizerId { get; set; }
    public EventStatus? StatusFilter { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

