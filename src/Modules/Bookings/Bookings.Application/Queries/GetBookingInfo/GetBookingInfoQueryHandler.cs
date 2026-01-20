using Bookings.Application.Mappings;
using Bookings.Domain.Interfaces;
using MediatR;
using SharedKernel.Common;

namespace Bookings.Application.Queries.GetBookingInfo;

public class GetBookingInfoQueryHandler : IRequestHandler<GetBookingInfoQuery, Result<BookingInfoDto>>
{
    private readonly IBookingRepository _bookingRepository;

    public GetBookingInfoQueryHandler(IBookingRepository bookingRepository)
    {
        _bookingRepository = bookingRepository;
    }

    public async Task<Result<BookingInfoDto>> Handle(GetBookingInfoQuery request, CancellationToken cancellationToken)
    {
        // Get booking
        var booking = await _bookingRepository.GetByIdAsync(request.BookingId, cancellationToken);
        if (booking == null)
        {
            return Result.Failure<BookingInfoDto>("Booking not found.");
        }

        var dto = new BookingInfoDto
        {
            Id = booking.Id,
            UserId = booking.UserId,
            EventId = booking.EventId,
            Status = booking.Status.ToString(),
            TotalAmount = booking.TotalAmount.Amount,
            Currency = booking.TotalAmount.Currency
        };

        return Result.Success(dto);
    }
}


