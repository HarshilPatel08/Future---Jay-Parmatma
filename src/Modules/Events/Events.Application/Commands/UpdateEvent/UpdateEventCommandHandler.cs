using Events.Application.DTOs;
using Events.Application.Interfaces;
using Events.Application.Mappings;
using Events.Domain.Entities;
using Events.Domain.Enums;
using Events.Domain.ValueObjects;
using Events.Infrastructure.Cache;
using Infrastructure.Cache;
using MediatR;
using Microsoft.Extensions.Logging;
using SharedKernel.Common;
using SharedKernel.Interfaces;

namespace Events.Application.Commands.UpdateEvent;

public class UpdateEventCommandHandler : IRequestHandler<UpdateEventCommand, Result<EventDto>>
{
    private readonly IRepository<Event> _eventRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuthorizationService _authorizationService;
    private readonly ICacheService _cacheService;
    private readonly ILogger<UpdateEventCommandHandler> _logger;

    public UpdateEventCommandHandler(
        IRepository<Event> eventRepository,
        IUnitOfWork unitOfWork,
        IAuthorizationService authorizationService,
        ICacheService cacheService,
        ILogger<UpdateEventCommandHandler> logger)
    {
        _eventRepository = eventRepository;
        _unitOfWork = unitOfWork;
        _authorizationService = authorizationService;
        _cacheService = cacheService;
        _logger = logger;
    }

    public async Task<Result<EventDto>> Handle(UpdateEventCommand request, CancellationToken cancellationToken)
    {
        // Check permission
        if (!await _authorizationService.HasPermissionAsync(request.OrganizerId, "events.update", cancellationToken))
        {
            return Result.Failure<EventDto>("Insufficient permissions to update events.");
        }

        // Get event
        var eventEntity = await _eventRepository.GetByIdAsync(request.EventId, cancellationToken);
        if (eventEntity == null)
        {
            return Result.Failure<EventDto>("Event not found.");
        }

        // Check ownership
        if (!await _authorizationService.IsEventOwnerAsync(request.OrganizerId, request.EventId, cancellationToken))
        {
            return Result.Failure<EventDto>("You can only update your own events.");
        }

        // Create location if provided
        Location? location = null;
        if (request.Location != null)
        {
            location = request.Location.Type switch
            {
                LocationType.Online => Location.CreateOnline(
                    request.Location.OnlineUrl!,
                    request.Location.PlatformName),
                LocationType.Offline => Location.CreateOffline(
                    request.Location.Address!,
                    request.Location.City!,
                    request.Location.Country!,
                    request.Location.State,
                    request.Location.PostalCode,
                    request.Location.VenueName),
                LocationType.Hybrid => Location.CreateHybrid(
                    request.Location.OnlineUrl!,
                    request.Location.Address!,
                    request.Location.City!,
                    request.Location.Country!,
                    request.Location.PlatformName,
                    request.Location.State,
                    request.Location.PostalCode,
                    request.Location.VenueName),
                _ => throw new ArgumentException("Invalid location type.")
            };
        }

        // Create schedule if provided
        EventSchedule? schedule = null;
        if (request.Schedule != null)
        {
            schedule = new EventSchedule(
                request.Schedule.StartDateTime,
                request.Schedule.EndDateTime,
                request.Schedule.Timezone);
        }

        // Update event
        eventEntity.Update(
            request.Title,
            request.Description,
            request.Category,
            location,
            schedule,
            request.MaximumAttendees,
            request.Price,
            request.Tags);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Invalidate cache
        try
        {
            // Invalidate specific event cache if published
            if (eventEntity.Status == EventStatus.Published)
            {
                await _cacheService.RemoveAsync(EventCacheKeys.GetPublicEventKey(request.EventId), cancellationToken);
            }
            
            // Invalidate all public list caches (event might appear in lists)
            await _cacheService.RemoveByPatternAsync(EventCacheKeys.GetPublicEventsListPattern(), cancellationToken);
            _logger.LogDebug("Invalidated cache after event update");
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Cache invalidation error after event update");
        }

        var dto = EventMapper.ToDto(eventEntity);
        return Result.Success(dto);
    }
}

