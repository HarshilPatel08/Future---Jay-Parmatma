using MediatR;
using SharedKernel.Common;

namespace Bookings.Application.Commands.CancelBooking;

public class CancelBookingCommand : IRequest<Result<Bookings.Application.DTOs.BookingDto>>
{
    public Guid BookingId { get; set; }
    public Guid UserId { get; set; }
    public string Reason { get; set; } = null!;
}


