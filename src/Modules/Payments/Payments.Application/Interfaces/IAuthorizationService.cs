namespace Payments.Application.Interfaces;

/// <summary>
/// Authorization service interface for permission checks
/// </summary>
public interface IAuthorizationService
{
    Task<bool> HasPermissionAsync(Guid userId, string permission, CancellationToken cancellationToken = default);
    Task<bool> IsPaymentOwnerAsync(Guid userId, Guid paymentId, CancellationToken cancellationToken = default);
    Task<bool> IsBookingOwnerAsync(Guid userId, Guid bookingId, CancellationToken cancellationToken = default);
}


