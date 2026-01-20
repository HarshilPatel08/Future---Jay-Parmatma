namespace Bookings.Application.DTOs;

public class BookingItemDto
{
    public string SeatNumber { get; set; } = null!;
    public string Row { get; set; } = null!;
    public string? Section { get; set; }
    public MoneyDto Price { get; set; } = null!;
}


