using Bookings.Application.DTOs;
using Bookings.Application.Interfaces;
using Bookings.Application.Mappings;
using Bookings.Domain.Entities;
using Bookings.Domain.Interfaces;
using Bookings.Domain.ValueObjects;
using MediatR;
using SharedKernel.Common;
using SharedKernel.Interfaces;

namespace Bookings.Application.Commands.CreateBooking;

public class CreateBookingCommandHandler : IRequestHandler<CreateBookingCommand, Result<CreateBookingResponseDto>>
{
    private readonly IBookingRepository _bookingRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuthorizationService _authorizationService;
    private readonly IEventService _eventService;
    private readonly ISeatLockService _seatLockService;
    private readonly TimeSpan _reservationDuration = TimeSpan.FromMinutes(15);

    public CreateBookingCommandHandler(
        IBookingRepository bookingRepository,
        IUnitOfWork unitOfWork,
        IAuthorizationService authorizationService,
        IEventService eventService,
        ISeatLockService seatLockService)
    {
        _bookingRepository = bookingRepository;
        _unitOfWork = unitOfWork;
        _authorizationService = authorizationService;
        _eventService = eventService;
        _seatLockService = seatLockService;
    }

    public async Task<Result<CreateBookingResponseDto>> Handle(CreateBookingCommand request, CancellationToken cancellationToken)
    {
        // Check permission
        if (!await _authorizationService.HasPermissionAsync(request.UserId, "bookings.create", cancellationToken))
        {
            return Result.Failure<CreateBookingResponseDto>("Insufficient permissions to create bookings.");
        }

        // Validate event exists and is published
        if (!await _eventService.EventExistsAsync(request.EventId, cancellationToken))
        {
            return Result.Failure<CreateBookingResponseDto>("Event not found.");
        }

        if (!await _eventService.IsEventPublishedAsync(request.EventId, cancellationToken))
        {
            return Result.Failure<CreateBookingResponseDto>("Event is not available for booking.");
        }

        // Validate capacity
        var availableCapacity = await _eventService.GetAvailableCapacityAsync(request.EventId, cancellationToken);
        if (availableCapacity < request.Seats.Count)
        {
            return Result.Failure<CreateBookingResponseDto>($"Insufficient capacity. Available: {availableCapacity}, Requested: {request.Seats.Count}");
        }

        // Convert DTOs to domain objects
        var seats = request.Seats.Select(s => Seat.Create(s.Row, s.Number, s.Section)).ToList();
        var eventPrice = await _eventService.GetEventPriceAsync(request.EventId, cancellationToken);
        var currency = "USD"; // TODO: Get from event or user preferences

        // Lock seats (atomic operation)
        var lockSuccess = await _seatLockService.LockSeatsAsync(request.EventId, seats, _reservationDuration, cancellationToken);
        if (!lockSuccess)
        {
            return Result.Failure<CreateBookingResponseDto>("One or more seats are already locked. Please try different seats.");
        }

        try
        {
            // Create booking items
            var bookingItems = seats.Select(seat => 
                new BookingItem(seat, Money.Create(eventPrice, currency))
            ).ToList();

            // Calculate total amount
            var totalAmount = bookingItems.Aggregate(
                Money.Create(0, currency),
                (sum, item) => sum.Add(item.Price)
            );

            // Create booking
            var booking = new Booking(
                request.UserId,
                request.EventId,
                bookingItems,
                totalAmount,
                _reservationDuration
            );

            await _bookingRepository.AddAsync(booking, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // Map to DTO
            var bookingDto = BookingMapper.ToDto(booking);
            var response = new CreateBookingResponseDto
            {
                Booking = bookingDto,
                ReservedUntil = booking.ReservedUntil!.Value
            };

            return Result.Success(response);
        }
        catch
        {
            // If booking creation fails, unlock seats
            await _seatLockService.UnlockSeatsAsync(request.EventId, seats, cancellationToken);
            throw;
        }
    }
}


