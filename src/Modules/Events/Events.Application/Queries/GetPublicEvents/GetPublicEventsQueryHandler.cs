using System.Linq;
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

namespace Events.Application.Queries.GetPublicEvents;

public class GetPublicEventsQueryHandler : IRequestHandler<GetPublicEventsQuery, Result<PagedResultDto<EventListItemDto>>>
{
    private readonly IRepository<Event> _eventRepository;
    private readonly ICacheService _cacheService;
    private readonly IConfiguration _configuration;
    private readonly ILogger<GetPublicEventsQueryHandler> _logger;
    private readonly TimeSpan _cacheExpiration;

    public GetPublicEventsQueryHandler(
        IRepository<Event> eventRepository,
        ICacheService cacheService,
        IConfiguration configuration,
        ILogger<GetPublicEventsQueryHandler> logger)
    {
        _eventRepository = eventRepository;
        _cacheService = cacheService;
        _configuration = configuration;
        _logger = logger;
        
        var expirationSeconds = int.Parse(_configuration["Cache:EventsExpirationSeconds"] ?? "60");
        _cacheExpiration = TimeSpan.FromSeconds(expirationSeconds);
    }

    public async Task<Result<PagedResultDto<EventListItemDto>>> Handle(GetPublicEventsQuery request, CancellationToken cancellationToken)
    {
        // Generate cache key
        var cacheKey = EventCacheKeys.GetPublicEventsListKey(
            request.StartDate,
            request.EndDate,
            request.City,
            request.Category,
            request.SearchTerm,
            request.Page,
            request.PageSize);

        // Try to get from cache
        try
        {
            var cachedResult = await _cacheService.GetAsync<PagedResultDto<EventListItemDto>>(cacheKey, cancellationToken);
            if (cachedResult != null)
            {
                _logger.LogDebug("Cache hit for key: {CacheKey}", cacheKey);
                return Result.Success(cachedResult);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Cache read error for key: {CacheKey}, falling back to database", cacheKey);
        }

        // Cache miss - query database
        _logger.LogDebug("Cache miss for key: {CacheKey}, querying database", cacheKey);

        // Get all published events
        var allEvents = await _eventRepository.FindAsync(
            e => e.Status == EventStatus.Published,
            cancellationToken);

        // Apply filters
        var filteredEvents = allEvents.ToList().AsQueryable();

        if (request.StartDate.HasValue)
        {
            filteredEvents = filteredEvents.Where(e => e.Schedule.StartDateTime >= request.StartDate.Value);
        }

        if (request.EndDate.HasValue)
        {
            filteredEvents = filteredEvents.Where(e => e.Schedule.EndDateTime <= request.EndDate.Value);
        }

        if (!string.IsNullOrWhiteSpace(request.City))
        {
            filteredEvents = filteredEvents.Where(e =>
                (e.Location.Type == LocationType.Offline || e.Location.Type == LocationType.Hybrid) &&
                e.Location.City != null &&
                e.Location.City.Equals(request.City, StringComparison.OrdinalIgnoreCase));
        }

        if (request.Category.HasValue)
        {
            filteredEvents = filteredEvents.Where(e => e.Category == request.Category.Value);
        }

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var searchTerm = request.SearchTerm.ToLowerInvariant();
            filteredEvents = filteredEvents.Where(e =>
                e.Title.ToLowerInvariant().Contains(searchTerm) ||
                e.Description.ToLowerInvariant().Contains(searchTerm) ||
                e.Tags.Any(t => t.ToLowerInvariant().Contains(searchTerm)));
        }

        // Get total count before pagination
        var totalCount = filteredEvents.Count();

        // Pagination
        var pagedEvents = filteredEvents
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

        // Store in cache
        try
        {
            await _cacheService.SetAsync(cacheKey, result, _cacheExpiration, cancellationToken);
            _logger.LogDebug("Cached result for key: {CacheKey}", cacheKey);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Cache write error for key: {CacheKey}", cacheKey);
            // Continue - cache failure shouldn't fail the request
        }

        return Result.Success(result);
    }
}
