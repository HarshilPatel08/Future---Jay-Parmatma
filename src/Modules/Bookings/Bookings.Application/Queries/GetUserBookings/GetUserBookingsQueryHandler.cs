using System.Linq;
using Bookings.Application.DTOs;
using Bookings.Application.Interfaces;
using Bookings.Application.Mappings;
using Bookings.Domain.Interfaces;
using MediatR;
using SharedKernel.Common;

namespace Bookings.Application.Queries.GetUserBookings;

public class GetUserBookingsQueryHandler : IRequestHandler<GetUserBookingsQuery, Result<PagedResultDto<BookingDto>>>
{
    private readonly IBookingRepository _bookingRepository;
    private readonly IAuthorizationService _authorizationService;

    public GetUserBookingsQueryHandler(
        IBookingRepository bookingRepository,
        IAuthorizationService authorizationService)
    {
        _bookingRepository = bookingRepository;
        _authorizationService = authorizationService;
    }

    public async Task<Result<PagedResultDto<BookingDto>>> Handle(GetUserBookingsQuery request, CancellationToken cancellationToken)
    {
        // Check permission
        if (!await _authorizationService.HasPermissionAsync(request.UserId, "bookings.read.own", cancellationToken))
        {
            return Result.Failure<PagedResultDto<BookingDto>>("Insufficient permissions.");
        }

        // Validate pagination
        if (request.Page < 1) request.Page = 1;
        if (request.PageSize < 1) request.PageSize = 20;
        if (request.PageSize > 100) request.PageSize = 100;

        // Get user's bookings
        var allBookings = await _bookingRepository.GetByUserIdAsync(request.UserId, cancellationToken);

        // Apply status filter
        var filteredBookings = allBookings.AsQueryable();
        if (request.StatusFilter.HasValue)
        {
            filteredBookings = filteredBookings.Where(b => b.Status == request.StatusFilter.Value);
        }

        var bookingsList = filteredBookings.OrderByDescending(b => b.CreatedAt).ToList();
        var totalCount = bookingsList.Count;

        // Apply pagination
        var pagedBookings = bookingsList
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToList();

        var dtos = pagedBookings.Select(BookingMapper.ToDto).ToList();

        var result = new PagedResultDto<BookingDto>
        {
            Data = dtos,
            Pagination = new PaginationMetadata
            {
                Page = request.Page,
                PageSize = request.PageSize,
                TotalCount = totalCount
            }
        };

        return Result.Success(result);
    }
}


