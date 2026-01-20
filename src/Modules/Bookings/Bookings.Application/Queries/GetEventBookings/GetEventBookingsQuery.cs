using Bookings.Application.DTOs;
using Bookings.Domain.Enums;
using MediatR;
using SharedKernel.Common;

namespace Bookings.Application.Queries.GetEventBookings;

public class GetEventBookingsQuery : IRequest<Result<PagedResultDto<BookingDto>>>
{
    public Guid EventId { get; set; }
    public Guid UserId { get; set; }
    public BookingStatus? StatusFilter { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}


