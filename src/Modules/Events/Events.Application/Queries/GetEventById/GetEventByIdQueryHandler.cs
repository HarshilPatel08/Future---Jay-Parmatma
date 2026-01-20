using Events.Application.DTOs;
using Events.Application.Mappings;
using Events.Domain.Entities;
using Events.Domain.Enums;
using Events.Infrastructure.Cache;
using Infrastructure.Cache;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SharedKernel.Common;
using SharedKernel.Interfaces;

namespace Events.Application.Queries.GetEventById;

public class GetEventByIdQueryHandler : IRequestHandler<GetEventByIdQuery, Result<EventDto>>
{
    private readonly IRepository<Event> _eventRepository;
    private readonly IAuthorizationService _authorizationService;
    private readonly ICacheService _cacheService;
    private readonly IConfiguration _configuration;
    private readonly ILogger<GetEventByIdQueryHandler> _logger;
    private readonly TimeSpan _cacheExpiration;

    public GetEventByIdQueryHandler(
        IRepository<Event> eventRepository,
        IAuthorizationService authorizationService,
        ICacheService cacheService,
        IConfiguration configuration,
        ILogger<GetEventByIdQueryHandler> logger)
    {
        _eventRepository = eventRepository;
        _authorizationService = authorizationService;
        _cacheService = cacheService;
        _configuration = configuration;
        _logger = logger;
        
        var expirationSeconds = int.Parse(_configuration["Cache:EventsExpirationSeconds"] ?? "60");
        _cacheExpiration = TimeSpan.FromSeconds(expirationSeconds);
    }

    public async Task<Result<EventDto>> Handle(GetEventByIdQuery request, CancellationToken cancellationToken)
    {
        var eventEntity = await _eventRepository.GetByIdAsync(request.EventId, cancellationToken);
        if (eventEntity == null)
        {
            return Result.Failure<EventDto>("Event not found.");
        }

        // Public events (Published) are accessible to everyone
        if (eventEntity.Status == EventStatus.Published)
        {
            // Try cache first for published events
            var cacheKey = EventCacheKeys.GetPublicEventKey(request.EventId);
            
            try
            {
                var cachedEvent = await _cacheService.GetAsync<EventDto>(cacheKey, cancellationToken);
                if (cachedEvent != null)
                {
                    _logger.LogDebug("Cache hit for event: {EventId}", request.EventId);
                    return Result.Success(cachedEvent);
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Cache read error for event: {EventId}, falling back to database", request.EventId);
            }

            // Cache miss - map and cache
            var dto = EventMapper.ToDto(eventEntity);
            
            try
            {
                await _cacheService.SetAsync(cacheKey, dto, _cacheExpiration, cancellationToken);
                _logger.LogDebug("Cached event: {EventId}", request.EventId);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Cache write error for event: {EventId}", request.EventId);
            }

            return Result.Success(dto);
        }

        // For non-published events, check permissions (no caching)
        if (request.UserId.HasValue)
        {
            var isOwner = await _authorizationService.IsEventOwnerAsync(request.UserId.Value, request.EventId, cancellationToken);
            var hasReadPermission = await _authorizationService.HasPermissionAsync(request.UserId.Value, "events.read", cancellationToken);

            if (isOwner || hasReadPermission)
            {
                var dto = EventMapper.ToDto(eventEntity);
                return Result.Success(dto);
            }
        }

        return Result.Failure<EventDto>("Insufficient permissions to view this event.");
    }
}
