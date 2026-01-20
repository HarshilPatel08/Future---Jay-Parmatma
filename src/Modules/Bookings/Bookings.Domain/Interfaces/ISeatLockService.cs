using Bookings.Domain.ValueObjects;

namespace Bookings.Domain.Interfaces;

/// <summary>
/// Service interface for Redis-based seat locking
/// </summary>
public interface ISeatLockService
{
    /// <summary>
    /// Lock seats for an event (atomic operation)
    /// </summary>
    /// <returns>True if all seats were locked successfully, false otherwise</returns>
    Task<bool> LockSeatsAsync(Guid eventId, List<Seat> seats, TimeSpan lockDuration, CancellationToken cancellationToken = default);

    /// <summary>
    /// Unlock seats for an event
    /// </summary>
    Task UnlockSeatsAsync(Guid eventId, List<Seat> seats, CancellationToken cancellationToken = default);

    /// <summary>
    /// Check if a seat is locked
    /// </summary>
    Task<bool> IsSeatLockedAsync(Guid eventId, Seat seat, CancellationToken cancellationToken = default);

    /// <summary>
    /// Extend lock duration for seats
    /// </summary>
    Task<bool> ExtendLockAsync(Guid eventId, List<Seat> seats, TimeSpan additionalTime, CancellationToken cancellationToken = default);
}


