namespace Payments.Domain.Interfaces;

/// <summary>
/// Service interface for Booking module integration
/// </summary>
public interface IBookingService
{
    /// <summary>
    /// Confirm a booking after successful payment
    /// </summary>
    Task<bool> ConfirmBookingAsync(Guid bookingId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Cancel a booking (e.g., when payment fails or is cancelled)
    /// </summary>
    Task<bool> CancelBookingAsync(Guid bookingId, string reason, CancellationToken cancellationToken = default);
}


