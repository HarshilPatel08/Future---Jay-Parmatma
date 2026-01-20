using FluentValidation;

namespace Payments.Application.Commands.FailPayment;

public class FailPaymentCommandValidator : AbstractValidator<FailPaymentCommand>
{
    public FailPaymentCommandValidator()
    {
        RuleFor(x => x.BookingId)
            .NotEmpty().WithMessage("BookingId is required.");

        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("UserId is required.");

        RuleFor(x => x.FailureReason)
            .NotEmpty().WithMessage("Failure reason is required.")
            .MaximumLength(1000).WithMessage("Failure reason cannot exceed 1000 characters.");
    }
}


