namespace Bookings.Application.DTOs;

public class CreateBookingRequestDto
{
    public Guid EventId { get; set; }
    public List<SeatDto> Seats { get; set; } = new();
}


