using Bookings.Application.DTOs;
using Bookings.Application.Interfaces;
using Bookings.Application.Mappings;
using Bookings.Domain.Interfaces;
using MediatR;
using SharedKernel.Common;
using SharedKernel.Interfaces;

namespace Bookings.Application.Commands.CancelBooking;

public class CancelBookingCommandHandler : IRequestHandler<CancelBookingCommand, Result<BookingDto>>
{
    private readonly IBookingRepository _bookingRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuthorizationService _authorizationService;
    private readonly ISeatLockService _seatLockService;

    public CancelBookingCommandHandler(
        IBookingRepository bookingRepository,
        IUnitOfWork unitOfWork,
        IAuthorizationService authorizationService,
        ISeatLockService seatLockService)
    {
        _bookingRepository = bookingRepository;
        _unitOfWork = unitOfWork;
        _authorizationService = authorizationService;
        _seatLockService = seatLockService;
    }

    public async Task<Result<BookingDto>> Handle(CancelBookingCommand request, CancellationToken cancellationToken)
    {
        // Get booking
        var booking = await _bookingRepository.GetByIdAsync(request.BookingId, cancellationToken);
        if (booking == null)
        {
            return Result.Failure<BookingDto>("Booking not found.");
        }

        // Check ownership or permission
        var isOwner = await _authorizationService.IsBookingOwnerAsync(request.UserId, request.BookingId, cancellationToken);
        var hasCancelPermission = await _authorizationService.HasPermissionAsync(request.UserId, "bookings.cancel", cancellationToken);

        if (!isOwner && !hasCancelPermission)
        {
            return Result.Failure<BookingDto>("Insufficient permissions to cancel this booking.");
        }

        try
        {
            // Get seats before cancelling
            var seats = booking.GetSeats();

            // Cancel booking (validates status in domain method)
            booking.Cancel(request.Reason);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // Unlock seats
            await _seatLockService.UnlockSeatsAsync(booking.EventId, seats, cancellationToken);

            var dto = BookingMapper.ToDto(booking);
            return Result.Success(dto);
        }
        catch (InvalidOperationException ex)
        {
            return Result.Failure<BookingDto>(ex.Message);
        }
        catch (ArgumentException ex)
        {
            return Result.Failure<BookingDto>(ex.Message);
        }
    }
}


