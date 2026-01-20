using MediatR;
using SharedKernel.Common;

namespace Bookings.Application.Queries.GetBookingInfo;

public class GetBookingInfoQuery : IRequest<Result<BookingInfoDto>>
{
    public Guid BookingId { get; set; }
}

public class BookingInfoDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid EventId { get; set; }
    public string Status { get; set; } = null!;
    public decimal TotalAmount { get; set; }
    public string Currency { get; set; } = "USD";
}


