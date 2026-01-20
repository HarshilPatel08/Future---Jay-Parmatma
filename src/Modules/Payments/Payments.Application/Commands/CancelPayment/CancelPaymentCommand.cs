using Payments.Application.DTOs;
using MediatR;
using SharedKernel.Common;

namespace Payments.Application.Commands.CancelPayment;

public class CancelPaymentCommand : IRequest<Result<PaymentDto>>
{
    public Guid UserId { get; set; }
    public Guid BookingId { get; set; }
    public string? Reason { get; set; }
}


