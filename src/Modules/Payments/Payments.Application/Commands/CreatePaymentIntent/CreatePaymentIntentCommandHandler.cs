using Payments.Application.DTOs;
using Payments.Application.Interfaces;
using Payments.Application.Mappings;
using Payments.Domain.Entities;
using Payments.Domain.Enums;
using Payments.Domain.Interfaces;
using Payments.Domain.ValueObjects;
using MediatR;
using SharedKernel.Common;
using SharedKernel.Interfaces;
using ApplicationBookingService = Payments.Application.Interfaces.IBookingService;

namespace Payments.Application.Commands.CreatePaymentIntent;

public class CreatePaymentIntentCommandHandler : IRequestHandler<CreatePaymentIntentCommand, Result<CreatePaymentIntentResponseDto>>
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuthorizationService _authorizationService;
    private readonly ApplicationBookingService _bookingService;
    private readonly IPaymentGateway _paymentGateway;
    private readonly PaymentProvider _defaultProvider = PaymentProvider.Stripe; // TODO: Make configurable

    public CreatePaymentIntentCommandHandler(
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

    public async Task<Result<CreatePaymentIntentResponseDto>> Handle(CreatePaymentIntentCommand request, CancellationToken cancellationToken)
    {
        // Check permission
        if (!await _authorizationService.HasPermissionAsync(request.UserId, "payments.create", cancellationToken))
        {
            return Result.Failure<CreatePaymentIntentResponseDto>("Insufficient permissions to create payments.");
        }

        // Get booking info
        var bookingInfo = await _bookingService.GetBookingInfoAsync(request.BookingId, cancellationToken);
        if (bookingInfo == null)
        {
            return Result.Failure<CreatePaymentIntentResponseDto>("Booking not found.");
        }

        // Check ownership
        if (!await _authorizationService.IsBookingOwnerAsync(request.UserId, request.BookingId, cancellationToken))
        {
            return Result.Failure<CreatePaymentIntentResponseDto>("You can only create payments for your own bookings.");
        }

        // Check booking status (must be Reserved)
        if (bookingInfo.Status != "Reserved")
        {
            return Result.Failure<CreatePaymentIntentResponseDto>($"Booking must be in Reserved status to create payment. Current status: {bookingInfo.Status}");
        }

        // Create payment amount from booking info
        var amount = Money.Create(bookingInfo.TotalAmount, bookingInfo.Currency);

        // Check for existing active payment
        var existingPayment = await _paymentRepository.GetByBookingIdAsync(request.BookingId, cancellationToken);
        if (existingPayment != null && existingPayment.Status == PaymentStatus.Pending)
        {
            // Return existing payment intent
            var existingDto = PaymentMapper.ToDto(existingPayment);
            return Result.Success(new CreatePaymentIntentResponseDto
            {
                Payment = existingDto,
                PaymentIntentId = existingPayment.PaymentIntentId?.Value ?? "",
                ClientSecret = "" // Would be retrieved from gateway
            });
        }


        // Create payment entity
        var payment = new Payment(
            request.BookingId,
            request.UserId,
            amount,
            _defaultProvider);

        // Create payment intent with gateway
        try
        {
            var metadata = new Dictionary<string, string>
            {
                { "bookingId", request.BookingId.ToString() },
                { "userId", request.UserId.ToString() }
            };

            var paymentIntentId = await _paymentGateway.CreatePaymentIntentAsync(amount, metadata, cancellationToken);
            payment.UpdatePaymentIntentId(paymentIntentId);

            await _paymentRepository.AddAsync(payment, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var dto = PaymentMapper.ToDto(payment);
            return Result.Success(new CreatePaymentIntentResponseDto
            {
                Payment = dto,
                PaymentIntentId = paymentIntentId.Value,
                ClientSecret = "" // Would be retrieved from gateway implementation
            });
        }
        catch (Exception ex)
        {
            return Result.Failure<CreatePaymentIntentResponseDto>($"Failed to create payment intent: {ex.Message}");
        }
    }
}

