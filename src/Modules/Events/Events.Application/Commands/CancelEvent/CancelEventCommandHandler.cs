using Events.Application.DTOs;
using Events.Application.Interfaces;
using Events.Application.Mappings;
using Events.Domain.Entities;
using Events.Infrastructure.Cache;
using Infrastructure.Cache;
using MediatR;
using Microsoft.Extensions.Logging;
using SharedKernel.Common;
using SharedKernel.Interfaces;

namespace Events.Application.Commands.CancelEvent;

public class CancelEventCommandHandler : IRequestHandler<CancelEventCommand, Result<EventDto>>
{
    private readonly IRepository<Event> _eventRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuthorizationService _authorizationService;
    private readonly ICacheService _cacheService;
    private readonly ILogger<CancelEventCommandHandler> _logger;

    public CancelEventCommandHandler(
        IRepository<Event> eventRepository,
        IUnitOfWork unitOfWork,
        IAuthorizationService authorizationService,
        ICacheService cacheService,
        ILogger<CancelEventCommandHandler> logger)
    {
        _eventRepository = eventRepository;
        _unitOfWork = unitOfWork;
        _authorizationService = authorizationService;
        _cacheService = cacheService;
        _logger = logger;
    }

    public async Task<Result<EventDto>> Handle(CancelEventCommand request, CancellationToken cancellationToken)
    {
        // Get event
        var eventEntity = await _eventRepository.GetByIdAsync(request.EventId, cancellationToken);
        if (eventEntity == null)
        {
            return Result.Failure<EventDto>("Event not found.");
        }

        // Check if user is organizer or has approve permission
        var isOwner = await _authorizationService.IsEventOwnerAsync(request.UserId, request.EventId, cancellationToken);
        var hasApprovePermission = await _authorizationService.HasPermissionAsync(request.UserId, "events.approve", cancellationToken);

        if (!isOwner && !hasApprovePermission)
        {
            return Result.Failure<EventDto>("Insufficient permissions to cancel this event.");
        }

        // If organizer, check update permission
        if (isOwner && !await _authorizationService.HasPermissionAsync(request.UserId, "events.update", cancellationToken))
        {
            return Result.Failure<EventDto>("Insufficient permissions.");
        }

        // Cancel event
        eventEntity.Cancel(request.Reason);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Invalidate cache
        try
        {
            // Remove specific event cache if it was published
            if (eventEntity.Status == EventStatus.Cancelled)
            {
                await _cacheService.RemoveAsync(EventCacheKeys.GetPublicEventKey(request.EventId), cancellationToken);
            }
            
            // Invalidate all public list caches (cancelled event should not appear)
            await _cacheService.RemoveByPatternAsync(EventCacheKeys.GetPublicEventsListPattern(), cancellationToken);
            _logger.LogDebug("Invalidated cache after event cancellation");
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Cache invalidation error after event cancellation");
        }

        var dto = EventMapper.ToDto(eventEntity);
        return Result.Success(dto);
    }
}

