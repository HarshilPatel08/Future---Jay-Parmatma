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

namespace Events.Application.Commands.CreateEvent;

public class CreateEventCommandHandler : IRequestHandler<CreateEventCommand, Result<EventDto>>
{
    private readonly IRepository<Event> _eventRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuthorizationService _authorizationService;
    private readonly ICacheService _cacheService;
    private readonly ILogger<CreateEventCommandHandler> _logger;

    public CreateEventCommandHandler(
        IRepository<Event> eventRepository,
        IUnitOfWork unitOfWork,
        IAuthorizationService authorizationService,
        ICacheService cacheService,
        ILogger<CreateEventCommandHandler> logger)
    {
        _eventRepository = eventRepository;
        _unitOfWork = unitOfWork;
        _authorizationService = authorizationService;
        _cacheService = cacheService;
        _logger = logger;
    }

    public async Task<Result<EventDto>> Handle(CreateEventCommand request, CancellationToken cancellationToken)
    {
        // Check permission
        if (!await _authorizationService.HasPermissionAsync(request.OrganizerId, "events.create", cancellationToken))
        {
            return Result.Failure<EventDto>("Insufficient permissions to create events.");
        }

        // Create location value object
        Location location = request.Location.Type switch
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

        // Create schedule value object
        var schedule = new EventSchedule(
            request.Schedule.StartDateTime,
            request.Schedule.EndDateTime,
            request.Schedule.Timezone);

        // Create event
        var eventEntity = new Event(
            request.Title,
            request.Description,
            request.Category,
            request.OrganizerId,
            location,
            schedule,
            request.MaximumAttendees,
            request.Price,
            request.Tags);

        await _eventRepository.AddAsync(eventEntity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Invalidate public events list cache (new event might appear in lists)
        try
        {
            await _cacheService.RemoveByPatternAsync(EventCacheKeys.GetPublicEventsListPattern(), cancellationToken);
            _logger.LogDebug("Invalidated public events list cache after event creation");
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Cache invalidation error after event creation");
        }

        // Map to DTO
        var dto = EventMapper.ToDto(eventEntity);
        return Result.Success(dto);
    }
}

