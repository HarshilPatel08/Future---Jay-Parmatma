using Payments.Application.DTOs;
using Payments.Application.Interfaces;
using Payments.Application.Mappings;
using Payments.Domain.Enums;
using Payments.Domain.Interfaces;
using Payments.Domain.ValueObjects;
using MediatR;
using SharedKernel.Common;
using SharedKernel.Interfaces;

namespace Payments.Application.Commands.RefundPayment;

public class RefundPaymentCommandHandler : IRequestHandler<RefundPaymentCommand, Result<PaymentDto>>
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuthorizationService _authorizationService;
    private readonly IPaymentGateway _paymentGateway;

    public RefundPaymentCommandHandler(
        IPaymentRepository paymentRepository,
        IUnitOfWork unitOfWork,
        IAuthorizationService authorizationService,
        IPaymentGateway paymentGateway)
    {
        _paymentRepository = paymentRepository;
        _unitOfWork = unitOfWork;
        _authorizationService = authorizationService;
        _paymentGateway = paymentGateway;
    }

    public async Task<Result<PaymentDto>> Handle(RefundPaymentCommand request, CancellationToken cancellationToken)
    {
        // Check permission
        if (!await _authorizationService.HasPermissionAsync(request.UserId, "payments.refund", cancellationToken))
        {
            return Result.Failure<PaymentDto>("Insufficient permissions to refund payments.");
        }

        // Get payment
        var payment = await _paymentRepository.GetByIdAsync(request.PaymentId, cancellationToken);
        if (payment == null)
        {
            return Result.Failure<PaymentDto>("Payment not found.");
        }

        // Validate payment is completed
        if (payment.Status != PaymentStatus.Completed)
        {
            return Result.Failure<PaymentDto>($"Only completed payments can be refunded. Current status: {payment.Status}");
        }

        // Validate refund amount doesn't exceed payment amount
        if (request.RefundAmount.HasValue && request.RefundAmount.Value > payment.Amount.Amount)
        {
            return Result.Failure<PaymentDto>($"Refund amount cannot exceed payment amount. Payment amount: {payment.Amount.Amount}");
        }

        try
        {
            if (payment.PaymentIntentId == null)
            {
                return Result.Failure<PaymentDto>("Payment intent ID is missing. Cannot process refund.");
            }

            // Determine refund amount
            Money? refundAmount = null;
            if (request.RefundAmount.HasValue)
            {
                refundAmount = Money.Create(request.RefundAmount.Value, payment.Amount.Currency);
            }

            // Refund payment with gateway
            var refundId = await _paymentGateway.RefundPaymentAsync(payment.PaymentIntentId, refundAmount, cancellationToken);

            // Refund payment in domain
            payment.Refund(request.Reason);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var dto = PaymentMapper.ToDto(payment);
            return Result.Success(dto);
        }
        catch (InvalidOperationException ex)
        {
            return Result.Failure<PaymentDto>(ex.Message);
        }
        catch (Exception ex)
        {
            return Result.Failure<PaymentDto>($"Error refunding payment: {ex.Message}");
        }
    }
}


