using FluentValidation;

namespace Bookings.Application.Commands.CreateBooking;

public class CreateBookingCommandValidator : AbstractValidator<CreateBookingCommand>
{
    public CreateBookingCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("UserId is required.");

        RuleFor(x => x.EventId)
            .NotEmpty().WithMessage("EventId is required.");

        RuleFor(x => x.Seats)
            .NotEmpty().WithMessage("At least one seat must be selected.")
            .Must(seats => seats.Count > 0).WithMessage("At least one seat must be selected.");

        RuleForEach(x => x.Seats)
            .SetValidator(new SeatDtoValidator());
    }
}

public class SeatDtoValidator : AbstractValidator<Bookings.Application.DTOs.SeatDto>
{
    public SeatDtoValidator()
    {
        RuleFor(x => x.Row)
            .NotEmpty().WithMessage("Row is required.");

        RuleFor(x => x.Number)
            .NotEmpty().WithMessage("Seat number is required.");
    }
}


