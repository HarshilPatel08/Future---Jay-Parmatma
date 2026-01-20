using Bookings.Application.DTOs;
using Bookings.Application.Interfaces;
using Bookings.Application.Mappings;
using Bookings.Domain.Interfaces;
using MediatR;
using SharedKernel.Common;
using SharedKernel.Interfaces;

namespace Bookings.Application.Commands.ConfirmBooking;

public class ConfirmBookingCommandHandler : IRequestHandler<ConfirmBookingCommand, Result<BookingDto>>
{
    private readonly IBookingRepository _bookingRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuthorizationService _authorizationService;

    public ConfirmBookingCommandHandler(
        IBookingRepository bookingRepository,
        IUnitOfWork unitOfWork,
        IAuthorizationService authorizationService)
    {
        _bookingRepository = bookingRepository;
        _unitOfWork = unitOfWork;
        _authorizationService = authorizationService;
    }

    public async Task<Result<BookingDto>> Handle(ConfirmBookingCommand request, CancellationToken cancellationToken)
    {
        // Get booking
        var booking = await _bookingRepository.GetByIdAsync(request.BookingId, cancellationToken);
        if (booking == null)
        {
            return Result.Failure<BookingDto>("Booking not found.");
        }

        // Check ownership or permission
        var isOwner = await _authorizationService.IsBookingOwnerAsync(request.UserId, request.BookingId, cancellationToken);
        if (!isOwner)
        {
            return Result.Failure<BookingDto>("Insufficient permissions to confirm this booking.");
        }

        try
        {
            // Confirm booking (validates status and expiry in domain method)
            booking.Confirm();
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var dto = BookingMapper.ToDto(booking);
            return Result.Success(dto);
        }
        catch (InvalidOperationException ex)
        {
            return Result.Failure<BookingDto>(ex.Message);
        }
    }
}


