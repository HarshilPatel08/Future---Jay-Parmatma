using Notifications.Application.DTOs;
using Notifications.Domain.Enums;
using MediatR;
using SharedKernel.Common;

namespace Notifications.Application.Commands.CreateNotification;

public class CreateNotificationCommand : IRequest<Result<NotificationDto>>
{
    public Guid UserId { get; set; }
    public NotificationType Type { get; set; }
    public string Title { get; set; } = null!;
    public string Message { get; set; } = null!;
    public string? EmailAddress { get; set; }
    public string? RelatedEntityType { get; set; }
    public Guid? RelatedEntityId { get; set; }
}


