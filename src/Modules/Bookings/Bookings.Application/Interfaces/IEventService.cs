namespace Bookings.Application.Interfaces;

/// <summary>
/// Service interface for event-related operations
/// </summary>
public interface IEventService
{
    Task<bool> EventExistsAsync(Guid eventId, CancellationToken cancellationToken = default);
    Task<bool> IsEventPublishedAsync(Guid eventId, CancellationToken cancellationToken = default);
    Task<int> GetAvailableCapacityAsync(Guid eventId, CancellationToken cancellationToken = default);
    Task<decimal> GetEventPriceAsync(Guid eventId, CancellationToken cancellationToken = default);
}


