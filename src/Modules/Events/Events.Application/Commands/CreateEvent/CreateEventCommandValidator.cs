using Events.Domain.Enums;
using FluentValidation;

namespace Events.Application.Commands.CreateEvent;

public class CreateEventCommandValidator : AbstractValidator<CreateEventCommand>
{
    public CreateEventCommandValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required.")
            .MaximumLength(200).WithMessage("Title cannot exceed 200 characters.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is required.")
            .MaximumLength(5000).WithMessage("Description cannot exceed 5000 characters.");

        RuleFor(x => x.MaximumAttendees)
            .GreaterThan(0).WithMessage("Maximum attendees must be greater than 0.");

        RuleFor(x => x.Price)
            .GreaterThanOrEqualTo(0).WithMessage("Price cannot be negative.");

        RuleFor(x => x.Schedule.StartDateTime)
            .NotEmpty().WithMessage("Start date is required.")
            .Must(BeInFuture).WithMessage("Start date must be in the future.");

        RuleFor(x => x.Schedule.EndDateTime)
            .NotEmpty().WithMessage("End date is required.")
            .GreaterThan(x => x.Schedule.StartDateTime).WithMessage("End date must be after start date.");

        RuleFor(x => x.Schedule.Timezone)
            .NotEmpty().WithMessage("Timezone is required.");

        RuleFor(x => x.Location)
            .NotNull().WithMessage("Location is required.");

        When(x => x.Location.Type == LocationType.Online || x.Location.Type == LocationType.Hybrid, () =>
        {
            RuleFor(x => x.Location.OnlineUrl)
                .NotEmpty().WithMessage("Online URL is required for online/hybrid events.");
        });

        When(x => x.Location.Type == LocationType.Offline || x.Location.Type == LocationType.Hybrid, () =>
        {
            RuleFor(x => x.Location.Address)
                .NotEmpty().WithMessage("Address is required for offline/hybrid events.");
            RuleFor(x => x.Location.City)
                .NotEmpty().WithMessage("City is required for offline/hybrid events.");
            RuleFor(x => x.Location.Country)
                .NotEmpty().WithMessage("Country is required for offline/hybrid events.");
        });
    }

    private bool BeInFuture(DateTime date)
    {
        return date > DateTime.UtcNow;
    }
}

