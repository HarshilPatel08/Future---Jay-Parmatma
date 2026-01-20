using Payments.Application.DTOs;
using Payments.Application.Interfaces;
using Payments.Application.Mappings;
using Payments.Domain.Interfaces;
using MediatR;
using SharedKernel.Common;

namespace Payments.Application.Queries.GetPaymentsByBooking;

public class GetPaymentsByBookingQueryHandler : IRequestHandler<GetPaymentsByBookingQuery, Result<List<PaymentDto>>>
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly IAuthorizationService _authorizationService;

    public GetPaymentsByBookingQueryHandler(
        IPaymentRepository paymentRepository,
        IAuthorizationService authorizationService)
    {
        _paymentRepository = paymentRepository;
        _authorizationService = authorizationService;
    }

    public async Task<Result<List<PaymentDto>>> Handle(GetPaymentsByBookingQuery request, CancellationToken cancellationToken)
    {
        // Check permission
        if (!await _authorizationService.HasPermissionAsync(request.UserId, "payments.read.own", cancellationToken))
        {
            return Result.Failure<List<PaymentDto>>("Insufficient permissions.");
        }

        // Check booking ownership
        if (!await _authorizationService.IsBookingOwnerAsync(request.UserId, request.BookingId, cancellationToken))
        {
            return Result.Failure<List<PaymentDto>>("Insufficient permissions to view payments for this booking.");
        }

        // Get payments
        var payment = await _paymentRepository.GetByBookingIdAsync(request.BookingId, cancellationToken);
        
        var payments = payment != null ? new List<Payments.Domain.Entities.Payment> { payment } : new List<Payments.Domain.Entities.Payment>();
        var dtos = payments.Select(PaymentMapper.ToDto).ToList();

        return Result.Success(dtos);
    }
}


