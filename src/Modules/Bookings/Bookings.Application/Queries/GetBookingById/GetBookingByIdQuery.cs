using Bookings.Application.DTOs;
using MediatR;
using SharedKernel.Common;

namespace Bookings.Application.Queries.GetBookingById;

public class GetBookingByIdQuery : IRequest<Result<BookingDto>>
{
    public Guid BookingId { get; set; }
    public Guid UserId { get; set; }
}


