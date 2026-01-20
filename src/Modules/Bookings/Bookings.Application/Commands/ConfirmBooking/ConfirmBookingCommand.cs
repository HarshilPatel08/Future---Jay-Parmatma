using Bookings.Application.DTOs;
using MediatR;
using SharedKernel.Common;

namespace Bookings.Application.Commands.ConfirmBooking;

public class ConfirmBookingCommand : IRequest<Result<BookingDto>>
{
    public Guid BookingId { get; set; }
    public Guid UserId { get; set; }
}


