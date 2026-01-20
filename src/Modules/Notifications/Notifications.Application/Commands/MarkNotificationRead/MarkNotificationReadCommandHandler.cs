using Notifications.Application.DTOs;
using Notifications.Application.Mappings;
using Notifications.Domain.Interfaces;
using SharedKernel.Common;
using SharedKernel.Interfaces;

namespace Notifications.Application.Commands.MarkNotificationRead;

public class MarkNotificationReadCommandHandler : IRequestHandler<MarkNotificationReadCommand, Result<NotificationDto>>
{
    private readonly INotificationRepository _notificationRepository;
    private readonly IUnitOfWork _unitOfWork;

    public MarkNotificationReadCommandHandler(
        INotificationRepository notificationRepository,
        IUnitOfWork unitOfWork)
    {
        _notificationRepository = notificationRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<NotificationDto>> Handle(MarkNotificationReadCommand request, CancellationToken cancellationToken)
    {
        var notification = await _notificationRepository.GetByIdForUserAsync(
            request.NotificationId,
            request.UserId,
            cancellationToken);

        if (notification == null)
        {
            return Result.Failure<NotificationDto>("Notification not found or access denied.");
        }

        try
        {
            notification.MarkAsRead();
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var dto = NotificationMapper.ToDto(notification);
            return Result.Success(dto);
        }
        catch (Exception ex)
        {
            return Result.Failure<NotificationDto>($"Error marking notification as read: {ex.Message}");
        }
    }
}


