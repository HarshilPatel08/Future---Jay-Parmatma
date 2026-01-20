using Payments.Application.DTOs;
using MediatR;
using SharedKernel.Common;

namespace Payments.Application.Queries.GetPaymentById;

public class GetPaymentByIdQuery : IRequest<Result<PaymentDto>>
{
    public Guid PaymentId { get; set; }
    public Guid UserId { get; set; }
}


