using Payments.Application.DTOs;
using Payments.Domain.Enums;
using MediatR;
using SharedKernel.Common;

namespace Payments.Application.Queries.GetPaymentsByUser;

public class GetPaymentsByUserQuery : IRequest<Result<PagedResultDto<PaymentDto>>>
{
    public Guid UserId { get; set; }
    public PaymentStatus? StatusFilter { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}


