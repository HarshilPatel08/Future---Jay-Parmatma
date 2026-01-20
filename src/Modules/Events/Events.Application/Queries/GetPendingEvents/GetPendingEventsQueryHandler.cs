using System.Linq;
using Events.Application.DTOs;
using Events.Application.Mappings;
using Events.Domain.Entities;
using Events.Domain.Enums;
using MediatR;
using SharedKernel.Common;
using SharedKernel.Interfaces;

namespace Events.Application.Queries.GetPendingEvents;

public class GetPendingEventsQueryHandler : IRequestHandler<GetPendingEventsQuery, Result<PagedResultDto<EventDto>>>
{
    private readonly IRepository<Event> _eventRepository;

    public GetPendingEventsQueryHandler(IRepository<Event> eventRepository)
    {
        _eventRepository = eventRepository;
    }

    public async Task<Result<PagedResultDto<EventDto>>> Handle(GetPendingEventsQuery request, CancellationToken cancellationToken)
    {
        // Validate pagination
        if (request.Page < 1) request.Page = 1;
        if (request.PageSize < 1) request.PageSize = 20;
        if (request.PageSize > 100) request.PageSize = 100;

        // Get all pending events (for total count)
        var allEvents = await _eventRepository.FindAsync(
            e => e.Status == EventStatus.PendingApproval,
            cancellationToken);

        var eventsList = allEvents.OrderByDescending(e => e.CreatedAt).ToList();
        var totalCount = eventsList.Count;

        // Apply pagination
        var pagedEvents = eventsList
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToList();

        var dtos = pagedEvents.Select(EventMapper.ToDto).ToList();

        var result = new PagedResultDto<EventDto>
        {
            Data = dtos,
            Pagination = new PaginationMetadata
            {
                Page = request.Page,
                PageSize = request.PageSize,
                TotalCount = totalCount
            }
        };

        return Result.Success(result);
    }
}

