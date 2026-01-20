using Payments.Application.DTOs;
using MediatR;
using SharedKernel.Common;

namespace Payments.Application.Commands.CreatePaymentIntent;

public class CreatePaymentIntentCommand : IRequest<Result<CreatePaymentIntentResponseDto>>
{
    public Guid UserId { get; set; }
    public Guid BookingId { get; set; }
}


