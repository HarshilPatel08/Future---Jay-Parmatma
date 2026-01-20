using Payments.Application.DTOs;
using MediatR;
using SharedKernel.Common;

namespace Payments.Application.Commands.FailPayment;

public class FailPaymentCommand : IRequest<Result<PaymentDto>>
{
    public Guid BookingId { get; set; }
    public Guid UserId { get; set; }
    public string FailureReason { get; set; } = null!;
}


