namespace Bookings.Application.DTOs;

public class CreateBookingResponseDto
{
    public BookingDto Booking { get; set; } = null!;
    public DateTime ReservedUntil { get; set; }
}


