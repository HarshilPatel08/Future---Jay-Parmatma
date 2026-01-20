using Bookings.Domain.Enums;

namespace Bookings.Application.DTOs;

public class BookingDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid EventId { get; set; }
    public BookingStatus Status { get; set; }
    public MoneyDto TotalAmount { get; set; } = null!;
    public List<BookingItemDto> Items { get; set; } = new();
    public DateTime CreatedAt { get; set; }
    public DateTime? ReservedUntil { get; set; }
    public DateTime? ConfirmedAt { get; set; }
    public DateTime? CancelledAt { get; set; }
    public string? CancellationReason { get; set; }
}


