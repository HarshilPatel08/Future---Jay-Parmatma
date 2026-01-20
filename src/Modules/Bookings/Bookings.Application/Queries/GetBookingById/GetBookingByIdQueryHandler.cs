using Bookings.Application.DTOs;
using Bookings.Application.Interfaces;
using Bookings.Application.Mappings;
using Bookings.Domain.Interfaces;
using MediatR;
using SharedKernel.Common;

namespace Bookings.Application.Queries.GetBookingById;

public class GetBookingByIdQueryHandler : IRequestHandler<GetBookingByIdQuery, Result<BookingDto>>
{
    private readonly IBookingRepository _bookingRepository;
    private readonly IAuthorizationService _authorizationService;

    public GetBookingByIdQueryHandler(
        IBookingRepository bookingRepository,
        IAuthorizationService authorizationService)
    {
        _bookingRepository = bookingRepository;
        _authorizationService = authorizationService;
    }

    public async Task<Result<BookingDto>> Handle(GetBookingByIdQuery request, CancellationToken cancellationToken)
    {
        // Check permission
        if (!await _authorizationService.HasPermissionAsync(request.UserId, "bookings.read.own", cancellationToken))
        {
            return Result.Failure<BookingDto>("Insufficient permissions.");
        }

        // Get booking
        var booking = await _bookingRepository.GetByIdAsync(request.BookingId, cancellationToken);
        if (booking == null)
        {
            return Result.Failure<BookingDto>("Booking not found.");
        }

        // Check ownership
        var isOwner = await _authorizationService.IsBookingOwnerAsync(request.UserId, request.BookingId, cancellationToken);
        if (!isOwner)
        {
            return Result.Failure<BookingDto>("Insufficient permissions to view this booking.");
        }

        var dto = BookingMapper.ToDto(booking);
        return Result.Success(dto);
    }
}


