namespace Payments.Application.Interfaces;

/// <summary>
/// Service interface for Booking module integration
/// </summary>
public interface IBookingService
{
    Task<BookingInfoDto?> GetBookingInfoAsync(Guid bookingId, CancellationToken cancellationToken = default);
    Task<bool> ConfirmBookingAsync(Guid bookingId, Guid userId, CancellationToken cancellationToken = default);
    Task<bool> CancelBookingAsync(Guid bookingId, Guid userId, string reason, CancellationToken cancellationToken = default);
}

public class BookingInfoDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid EventId { get; set; }
    public string Status { get; set; } = null!;
    public decimal TotalAmount { get; set; }
    public string Currency { get; set; } = "USD";
}

