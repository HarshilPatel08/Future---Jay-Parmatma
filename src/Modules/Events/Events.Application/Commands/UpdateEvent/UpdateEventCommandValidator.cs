using FluentValidation;

namespace Events.Application.Commands.UpdateEvent;

public class UpdateEventCommandValidator : AbstractValidator<UpdateEventCommand>
{
    public UpdateEventCommandValidator()
    {
        RuleFor(x => x.EventId)
            .NotEmpty().WithMessage("Event ID is required.");

        When(x => !string.IsNullOrWhiteSpace(x.Title), () =>
        {
            RuleFor(x => x.Title)
                .MaximumLength(200).WithMessage("Title cannot exceed 200 characters.");
        });

        When(x => !string.IsNullOrWhiteSpace(x.Description), () =>
        {
            RuleFor(x => x.Description)
                .MaximumLength(5000).WithMessage("Description cannot exceed 5000 characters.");
        });

        When(x => x.MaximumAttendees.HasValue, () =>
        {
            RuleFor(x => x.MaximumAttendees!.Value)
                .GreaterThan(0).WithMessage("Maximum attendees must be greater than 0.");
        });

        When(x => x.Price.HasValue, () =>
        {
            RuleFor(x => x.Price!.Value)
                .GreaterThanOrEqualTo(0).WithMessage("Price cannot be negative.");
        });

        When(x => x.Schedule != null, () =>
        {
            RuleFor(x => x.Schedule!.StartDateTime)
                .NotEmpty().WithMessage("Start date is required.")
                .Must(BeInFuture).WithMessage("Start date must be in the future.");

            RuleFor(x => x.Schedule!.EndDateTime)
                .NotEmpty().WithMessage("End date is required.")
                .GreaterThan(x => x.Schedule!.StartDateTime).WithMessage("End date must be after start date.");
        });
    }

    private bool BeInFuture(DateTime date)
    {
        return date > DateTime.UtcNow;
    }
}


