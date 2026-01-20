using System.Linq;
using Events.Application.DTOs;
using Events.Application.Interfaces;
using Events.Application.Mappings;
using Events.Domain.Entities;
using MediatR;
using SharedKernel.Common;
using SharedKernel.Interfaces;

namespace Events.Application.Queries.GetEventsByOrganizer;

public class GetEventsByOrganizerQueryHandler : IRequestHandler<GetEventsByOrganizerQuery, Result<PagedResultDto<EventListItemDto>>>
{
    private readonly IRepository<Event> _eventRepository;
    private readonly IAuthorizationService _authorizationService;

    public GetEventsByOrganizerQueryHandler(
        IRepository<Event> eventRepository,
        IAuthorizationService authorizationService)
    {
        _eventRepository = eventRepository;
        _authorizationService = authorizationService;
    }

    public async Task<Result<PagedResultDto<EventListItemDto>>> Handle(GetEventsByOrganizerQuery request, CancellationToken cancellationToken)
    {
        // Check permission
        if (!await _authorizationService.HasPermissionAsync(request.OrganizerId, "events.read", cancellationToken))
        {
            return Result.Failure<PagedResultDto<EventListItemDto>>("Insufficient permissions.");
        }

        // Validate pagination
        if (request.Page < 1) request.Page = 1;
        if (request.PageSize < 1) request.PageSize = 20;
        if (request.PageSize > 100) request.PageSize = 100;

        // Get all matching events (for total count)
        var allEvents = await _eventRepository.FindAsync(
            e => e.OrganizerId == request.OrganizerId &&
                 (request.StatusFilter == null || e.Status == request.StatusFilter.Value),
            cancellationToken);

        var eventsList = allEvents.ToList();
        var totalCount = eventsList.Count;

        // Apply pagination
        var pagedEvents = eventsList
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToList();

        var dtos = pagedEvents.Select(EventMapper.ToListItemDto).ToList();

        var result = new PagedResultDto<EventListItemDto>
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

