using Notifications.Application.DTOs;
using Notifications.Domain.Entities;

namespace Notifications.Application.Mappings;

public static class NotificationMapper
{
    public static NotificationDto ToDto(Notification notification)
    {
        return new NotificationDto
        {
            Id = notification.Id,
            UserId = notification.UserId,
            Type = notification.Type.ToString(),
            Status = notification.Status.ToString(),
            Title = notification.Title,
            Message = notification.Message,
            EmailAddress = notification.EmailAddress,
            RelatedEntityType = notification.RelatedEntityType,
            RelatedEntityId = notification.RelatedEntityId,
            CreatedAt = notification.CreatedAt,
            SentAt = notification.SentAt,
            ReadAt = notification.ReadAt,
            IsRead = notification.IsRead,
            FailureReason = notification.FailureReason,
            RetryCount = notification.RetryCount
        };
    }
}


