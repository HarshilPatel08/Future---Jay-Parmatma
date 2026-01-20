using Bookings.Application.DTOs;
using MediatR;
using SharedKernel.Common;

namespace Bookings.Application.Commands.CreateBooking;

public class CreateBookingCommand : IRequest<Result<CreateBookingResponseDto>>
{
    public Guid UserId { get; set; }
    public Guid EventId { get; set; }
    public List<SeatDto> Seats { get; set; } = new();
}


