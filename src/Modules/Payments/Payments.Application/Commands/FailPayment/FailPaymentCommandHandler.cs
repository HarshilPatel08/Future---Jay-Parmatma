using Payments.Application.DTOs;
using Payments.Application.Interfaces;
using Payments.Application.Mappings;
using Payments.Domain.Enums;
using Payments.Domain.Interfaces;
using MediatR;
using SharedKernel.Common;
using SharedKernel.Interfaces;
using ApplicationBookingService = Payments.Application.Interfaces.IBookingService;

namespace Payments.Application.Commands.FailPayment;

public class FailPaymentCommandHandler : IRequestHandler<FailPaymentCommand, Result<PaymentDto>>
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuthorizationService _authorizationService;
    private readonly ApplicationBookingService _bookingService;

    public FailPaymentCommandHandler(
        IPaymentRepository paymentRepository,
        IUnitOfWork unitOfWork,
        IAuthorizationService authorizationService,
        ApplicationBookingService bookingService)
    {
        _paymentRepository = paymentRepository;
        _unitOfWork = unitOfWork;
        _authorizationService = authorizationService;
        _bookingService = bookingService;
    }

    public async Task<Result<PaymentDto>> Handle(FailPaymentCommand request, CancellationToken cancellationToken)
    {
        // Get payment by booking ID
        var payment = await _paymentRepository.GetByBookingIdAsync(request.BookingId, cancellationToken);
        if (payment == null)
        {
            return Result.Failure<PaymentDto>("Payment not found for this booking.");
        }

        // Idempotency check: If already failed, return success
        if (payment.Status == PaymentStatus.Failed)
        {
            var dto = PaymentMapper.ToDto(payment);
            return Result.Success(dto);
        }

        // Validate payment is pending
        if (payment.Status != PaymentStatus.Pending)
        {
            return Result.Failure<PaymentDto>($"Payment cannot be failed. Current status: {payment.Status}");
        }

        try
        {
            // Fail payment in domain
            payment.Fail(request.FailureReason);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // Cancel booking
            await _bookingService.CancelBookingAsync(request.BookingId, request.UserId, request.FailureReason, cancellationToken);

            var dto = PaymentMapper.ToDto(payment);
            return Result.Success(dto);
        }
        catch (InvalidOperationException ex)
        {
            return Result.Failure<PaymentDto>(ex.Message);
        }
        catch (Exception ex)
        {
            return Result.Failure<PaymentDto>($"Error failing payment: {ex.Message}");
        }
    }
}

