using Notifications.Application.DTOs;
using MediatR;
using SharedKernel.Common;

namespace Notifications.Application.Commands.MarkNotificationRead;

public class MarkNotificationReadCommand : IRequest<Result<NotificationDto>>
{
    public Guid NotificationId { get; set; }
    public Guid UserId { get; set; }
}


