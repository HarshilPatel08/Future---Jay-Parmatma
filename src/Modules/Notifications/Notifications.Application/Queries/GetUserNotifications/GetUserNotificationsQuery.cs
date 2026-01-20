using Notifications.Application.DTOs;
using Notifications.Domain.Enums;
using MediatR;
using SharedKernel.Common;

namespace Notifications.Application.Queries.GetUserNotifications;

public class GetUserNotificationsQuery : IRequest<Result<PagedResultDto<NotificationDto>>>
{
    public Guid UserId { get; set; }
    public NotificationType? TypeFilter { get; set; }
    public bool? IsReadFilter { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}


