using Events.Application.DTOs;
using MediatR;
using SharedKernel.Common;

namespace Events.Application.Queries.GetPublicEvents;

public class GetPublicEventsQuery : IRequest<Result<PagedResultDto<EventListItemDto>>>
{
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? City { get; set; }
    public Events.Domain.Enums.EventCategory? Category { get; set; }
    public string? SearchTerm { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}
