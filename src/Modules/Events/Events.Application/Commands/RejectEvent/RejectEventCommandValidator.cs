using FluentValidation;

namespace Events.Application.Commands.RejectEvent;

public class RejectEventCommandValidator : AbstractValidator<RejectEventCommand>
{
    public RejectEventCommandValidator()
    {
        RuleFor(x => x.EventId)
            .NotEmpty().WithMessage("Event ID is required.");

        RuleFor(x => x.Reason)
            .NotEmpty().WithMessage("Rejection reason is required.")
            .MaximumLength(1000).WithMessage("Rejection reason cannot exceed 1000 characters.");
    }
}


