using Payments.Application.DTOs;
using MediatR;
using SharedKernel.Common;

namespace Payments.Application.Commands.ConfirmPayment;

public class ConfirmPaymentCommand : IRequest<Result<PaymentDto>>
{
    public Guid UserId { get; set; }
    public Guid BookingId { get; set; }
    public string PaymentIntentId { get; set; } = null!;
}


