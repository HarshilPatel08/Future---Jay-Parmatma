namespace Bookings.Application.Interfaces;

/// <summary>
/// Authorization service interface for permission checks
/// </summary>
public interface IAuthorizationService
{
    Task<bool> HasPermissionAsync(Guid userId, string permission, CancellationToken cancellationToken = default);
    Task<bool> IsBookingOwnerAsync(Guid userId, Guid bookingId, CancellationToken cancellationToken = default);
    Task<bool> IsEventOrganizerAsync(Guid userId, Guid eventId, CancellationToken cancellationToken = default);
}


