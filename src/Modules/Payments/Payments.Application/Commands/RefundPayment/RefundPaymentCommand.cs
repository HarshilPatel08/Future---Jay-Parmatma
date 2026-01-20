using Payments.Application.DTOs;
using MediatR;
using SharedKernel.Common;

namespace Payments.Application.Commands.RefundPayment;

public class RefundPaymentCommand : IRequest<Result<PaymentDto>>
{
    public Guid UserId { get; set; }
    public Guid PaymentId { get; set; }
    public decimal? RefundAmount { get; set; }
    public string? Reason { get; set; }
}


