using Payments.Application.DTOs;
using Payments.Application.Interfaces;
using Payments.Application.Mappings;
using Payments.Domain.Interfaces;
using MediatR;
using SharedKernel.Common;

namespace Payments.Application.Queries.GetPaymentById;

public class GetPaymentByIdQueryHandler : IRequestHandler<GetPaymentByIdQuery, Result<PaymentDto>>
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly IAuthorizationService _authorizationService;

    public GetPaymentByIdQueryHandler(
        IPaymentRepository paymentRepository,
        IAuthorizationService authorizationService)
    {
        _paymentRepository = paymentRepository;
        _authorizationService = authorizationService;
    }

    public async Task<Result<PaymentDto>> Handle(GetPaymentByIdQuery request, CancellationToken cancellationToken)
    {
        // Check permission
        if (!await _authorizationService.HasPermissionAsync(request.UserId, "payments.read.own", cancellationToken))
        {
            return Result.Failure<PaymentDto>("Insufficient permissions.");
        }

        // Get payment
        var payment = await _paymentRepository.GetByIdAsync(request.PaymentId, cancellationToken);
        if (payment == null)
        {
            return Result.Failure<PaymentDto>("Payment not found.");
        }

        // Check ownership
        if (!await _authorizationService.IsPaymentOwnerAsync(request.UserId, request.PaymentId, cancellationToken))
        {
            return Result.Failure<PaymentDto>("Insufficient permissions to view this payment.");
        }

        var dto = PaymentMapper.ToDto(payment);
        return Result.Success(dto);
    }
}


