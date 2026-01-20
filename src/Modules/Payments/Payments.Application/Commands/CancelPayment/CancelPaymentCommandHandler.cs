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

namespace Payments.Application.Commands.CancelPayment;

public class CancelPaymentCommandHandler : IRequestHandler<CancelPaymentCommand, Result<PaymentDto>>
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuthorizationService _authorizationService;
    private readonly ApplicationBookingService _bookingService;
    private readonly IPaymentGateway _paymentGateway;

    public CancelPaymentCommandHandler(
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

    public async Task<Result<PaymentDto>> Handle(CancelPaymentCommand request, CancellationToken cancellationToken)
    {
        // Check permission
        if (!await _authorizationService.HasPermissionAsync(request.UserId, "payments.cancel", cancellationToken))
        {
            return Result.Failure<PaymentDto>("Insufficient permissions to cancel payments.");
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
            return Result.Failure<PaymentDto>("You can only cancel your own payments.");
        }

        // Validate payment is pending
        if (payment.Status != PaymentStatus.Pending)
        {
            return Result.Failure<PaymentDto>($"Payment cannot be cancelled. Current status: {payment.Status}");
        }

        try
        {
            var reason = request.Reason ?? "User cancellation";

            // Cancel payment with gateway (if payment intent exists)
            if (payment.PaymentIntentId != null)
            {
                await _paymentGateway.CancelPaymentAsync(payment.PaymentIntentId, cancellationToken);
            }

            // Cancel payment in domain
            payment.Cancel(reason);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // Cancel booking
            await _bookingService.CancelBookingAsync(request.BookingId, request.UserId, reason, cancellationToken);

            var dto = PaymentMapper.ToDto(payment);
            return Result.Success(dto);
        }
        catch (InvalidOperationException ex)
        {
            return Result.Failure<PaymentDto>(ex.Message);
        }
        catch (Exception ex)
        {
            return Result.Failure<PaymentDto>($"Error cancelling payment: {ex.Message}");
        }
    }
}

