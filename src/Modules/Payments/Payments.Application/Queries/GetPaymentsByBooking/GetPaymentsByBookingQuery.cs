using Payments.Application.DTOs;
using MediatR;
using SharedKernel.Common;

namespace Payments.Application.Queries.GetPaymentsByBooking;

public class GetPaymentsByBookingQuery : IRequest<Result<List<PaymentDto>>>
{
    public Guid BookingId { get; set; }
    public Guid UserId { get; set; }
}


