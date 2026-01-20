using Events.Application.DTOs;
using Events.Application.Interfaces;
using Events.Application.Mappings;
using Events.Domain.Entities;
using Events.Infrastructure.Cache;
using Infrastructure.Cache;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SharedKernel.Common;
using SharedKernel.Interfaces;

namespace Events.Application.Commands.PublishEvent;

public class PublishEventCommandHandler : IRequestHandler<PublishEventCommand, Result<EventDto>>
{
    private readonly IRepository<Event> _eventRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuthorizationService _authorizationService;
    private readonly ICacheService _cacheService;
    private readonly IConfiguration _configuration;
    private readonly ILogger<PublishEventCommandHandler> _logger;
    private readonly TimeSpan _cacheExpiration;

    public PublishEventCommandHandler(
        IRepository<Event> eventRepository,
        IUnitOfWork unitOfWork,
        IAuthorizationService authorizationService,
        ICacheService cacheService,
        IConfiguration configuration,
        ILogger<PublishEventCommandHandler> logger)
    {
        _eventRepository = eventRepository;
        _unitOfWork = unitOfWork;
        _authorizationService = authorizationService;
        _cacheService = cacheService;
        _configuration = configuration;
        _logger = logger;
        
        var expirationSeconds = int.Parse(_configuration["Cache:EventsExpirationSeconds"] ?? "60");
        _cacheExpiration = TimeSpan.FromSeconds(expirationSeconds);
    }

    public async Task<Result<EventDto>> Handle(PublishEventCommand request, CancellationToken cancellationToken)
    {
        // Check permission
        if (!await _authorizationService.HasPermissionAsync(request.OrganizerId, "events.update", cancellationToken))
        {
            return Result.Failure<EventDto>("Insufficient permissions.");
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
            return Result.Failure<EventDto>("You can only publish your own events.");
        }

        // Publish event
        eventEntity.Publish();
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Cache invalidation and population
        try
        {
            // Invalidate all public list caches (new published event)
            await _cacheService.RemoveByPatternAsync(EventCacheKeys.GetPublicEventsListPattern(), cancellationToken);
            
            // Cache the newly published event
            var dto = EventMapper.ToDto(eventEntity);
            await _cacheService.SetAsync(
                EventCacheKeys.GetPublicEventKey(request.EventId),
                dto,
                _cacheExpiration,
                cancellationToken);
            
            _logger.LogDebug("Invalidated list cache and cached published event: {EventId}", request.EventId);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Cache operation error after event publish");
        }

        var resultDto = EventMapper.ToDto(eventEntity);
        return Result.Success(resultDto);
    }
}

