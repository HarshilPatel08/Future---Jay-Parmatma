using Payments.Application.DTOs;
using Payments.Application.Interfaces;
using Payments.Application.Mappings;
using Payments.Domain.Enums;
using Payments.Domain.Interfaces;
using Payments.Domain.ValueObjects;
using MediatR;
using SharedKernel.Common;
using SharedKernel.Interfaces;
using ApplicationBookingService = Payments.Application.Interfaces.IBookingService;

namespace Payments.Application.Commands.ConfirmPayment;

public class ConfirmPaymentCommandHandler : IRequestHandler<ConfirmPaymentCommand, Result<PaymentDto>>
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuthorizationService _authorizationService;
    private readonly ApplicationBookingService _bookingService;
    private readonly IPaymentGateway _paymentGateway;

    public ConfirmPaymentCommandHandler(
        IPaymentRepository paymentRepository,
        IUnitOfWork unitOfWork,
        IAuthorizationService authorizationService,
        ApplicationBookingService bookingService,
        IPaymentGateway paymentGateway)
    {
        _paymentRepository = paymentRepository;
        _unitOfWork = unitOfWork;
        _authorizationService = authorizationService;
        _bookingService = bookingService;
        _paymentGateway = paymentGateway;
    }

    public async Task<Result<PaymentDto>> Handle(ConfirmPaymentCommand request, CancellationToken cancellationToken)
    {
        // Check permission
        if (!await _authorizationService.HasPermissionAsync(request.UserId, "payments.confirm", cancellationToken))
        {
            return Result.Failure<PaymentDto>("Insufficient permissions to confirm payments.");
        }

        // Get payment by booking ID
        var payment = await _paymentRepository.GetByBookingIdAsync(request.BookingId, cancellationToken);
        if (payment == null)
        {
            return Result.Failure<PaymentDto>("Payment not found for this booking.");
        }

        // Check ownership
        if (!await _authorizationService.IsPaymentOwnerAsync(request.UserId, payment.Id, cancellationToken))
        {
            return Result.Failure<PaymentDto>("You can only confirm your own payments.");
        }

        // Idempotency check: If already confirmed, return success
        if (payment.Status == PaymentStatus.Completed)
        {
            var dto = PaymentMapper.ToDto(payment);
            return Result.Success(dto);
        }

        // Validate payment is pending
        if (payment.Status != PaymentStatus.Pending)
        {
            return Result.Failure<PaymentDto>($"Payment cannot be confirmed. Current status: {payment.Status}");
        }

        // Validate payment intent ID matches
        if (payment.PaymentIntentId == null || payment.PaymentIntentId.Value != request.PaymentIntentId)
        {
            return Result.Failure<PaymentDto>("Payment intent ID mismatch.");
        }

        try
        {
            // Confirm payment with gateway
            var paymentIntentId = PaymentIntentId.Create(request.PaymentIntentId);
            var confirmed = await _paymentGateway.ConfirmPaymentAsync(paymentIntentId, cancellationToken);
            
            if (!confirmed)
            {
                return Result.Failure<PaymentDto>("Payment gateway confirmation failed.");
            }

            // Confirm payment in domain
            payment.Confirm(paymentIntentId);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // Confirm booking
            var bookingConfirmed = await _bookingService.ConfirmBookingAsync(request.BookingId, request.UserId, cancellationToken);
            if (!bookingConfirmed)
            {
                // Payment confirmed but booking confirmation failed - this is a critical error
                // In production, you'd want to handle this with compensation/rollback
                return Result.Failure<PaymentDto>("Payment confirmed but booking confirmation failed. Please contact support.");
            }

            var dto = PaymentMapper.ToDto(payment);
            return Result.Success(dto);
        }
        catch (InvalidOperationException ex)
        {
            return Result.Failure<PaymentDto>(ex.Message);
        }
        catch (Exception ex)
        {
            return Result.Failure<PaymentDto>($"Error confirming payment: {ex.Message}");
        }
    }
}

