using Payments.Application.Interfaces;
using Bookings.Application.Commands.ConfirmBooking;
using Bookings.Application.Commands.CancelBooking;
using Bookings.Application.Queries.GetBookingInfo;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Payments.Infrastructure.Services;

/// <summary>
/// Booking service implementation for Payment module integration
/// Uses MediatR to call Booking module commands and queries
/// </summary>
public class BookingService : Payments.Application.Interfaces.IBookingService
{
    private readonly IMediator _mediator;
    private readonly ILogger<BookingService> _logger;

    public BookingService(IMediator mediator, ILogger<BookingService> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    public async Task<BookingInfoDto?> GetBookingInfoAsync(Guid bookingId, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = new GetBookingInfoQuery
            {
                BookingId = bookingId
            };

            var result = await _mediator.Send(query, cancellationToken);

            if (result.IsFailure)
            {
                _logger.LogWarning("Failed to get booking info for booking {BookingId}: {Error}", bookingId, result.Error);
                return null;
            }

            var bookingInfo = result.Value;
            return new BookingInfoDto
            {
                Id = bookingInfo.Id,
                UserId = bookingInfo.UserId,
                EventId = bookingInfo.EventId,
                Status = bookingInfo.Status,
                TotalAmount = bookingInfo.TotalAmount,
                Currency = bookingInfo.Currency
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting booking info for booking {BookingId}", bookingId);
            return null;
        }
    }

    public async Task<bool> ConfirmBookingAsync(Guid bookingId, Guid userId, CancellationToken cancellationToken = default)
    {
        try
        {
            var command = new ConfirmBookingCommand
            {
                BookingId = bookingId,
                UserId = userId
            };

            var result = await _mediator.Send(command, cancellationToken);

            if (result.IsSuccess)
            {
                _logger.LogInformation("Booking {BookingId} confirmed successfully", bookingId);
                return true;
            }

            _logger.LogWarning("Failed to confirm booking {BookingId}: {Error}", bookingId, result.Error);
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error confirming booking {BookingId}", bookingId);
            return false;
        }
    }

    public async Task<bool> CancelBookingAsync(Guid bookingId, Guid userId, string reason, CancellationToken cancellationToken = default)
    {
        try
        {
            var command = new CancelBookingCommand
            {
                BookingId = bookingId,
                UserId = userId,
                Reason = reason
            };

            var result = await _mediator.Send(command, cancellationToken);

            if (result.IsSuccess)
            {
                _logger.LogInformation("Booking {BookingId} cancelled successfully", bookingId);
                return true;
            }

            _logger.LogWarning("Failed to cancel booking {BookingId}: {Error}", bookingId, result.Error);
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error cancelling booking {BookingId}", bookingId);
            return false;
        }
    }
}

