using FluentValidation;

namespace Notifications.Application.Commands.CreateNotification;

public class CreateNotificationCommandValidator : AbstractValidator<CreateNotificationCommand>
{
    public CreateNotificationCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("UserId is required.");

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required.")
            .MaximumLength(200).WithMessage("Title cannot exceed 200 characters.");

        RuleFor(x => x.Message)
            .NotEmpty().WithMessage("Message is required.")
            .MaximumLength(2000).WithMessage("Message cannot exceed 2000 characters.");

        RuleFor(x => x.EmailAddress)
            .EmailAddress().When(x => !string.IsNullOrEmpty(x.EmailAddress))
            .WithMessage("EmailAddress must be a valid email address.");

        RuleFor(x => x.EmailAddress)
            .NotEmpty().When(x => x.Type == Notifications.Domain.Enums.NotificationType.Email)
            .WithMessage("EmailAddress is required for email notifications.");
    }
}


