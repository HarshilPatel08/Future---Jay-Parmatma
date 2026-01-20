using Notifications.Application.DTOs;
using MediatR;
using SharedKernel.Common;

namespace Notifications.Application.Commands.MarkNotificationSent;

public class MarkNotificationSentCommand : IRequest<Result<NotificationDto>>
{
    public Guid NotificationId { get; set; }
}


