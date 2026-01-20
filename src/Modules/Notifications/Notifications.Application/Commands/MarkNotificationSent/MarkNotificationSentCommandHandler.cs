using Notifications.Application.DTOs;
using Notifications.Application.Mappings;
using Notifications.Domain.Interfaces;
using SharedKernel.Common;
using SharedKernel.Interfaces;

namespace Notifications.Application.Commands.MarkNotificationSent;

public class MarkNotificationSentCommandHandler : IRequestHandler<MarkNotificationSentCommand, Result<NotificationDto>>
{
    private readonly INotificationRepository _notificationRepository;
    private readonly IUnitOfWork _unitOfWork;

    public MarkNotificationSentCommandHandler(
        INotificationRepository notificationRepository,
        IUnitOfWork unitOfWork)
    {
        _notificationRepository = notificationRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<NotificationDto>> Handle(MarkNotificationSentCommand request, CancellationToken cancellationToken)
    {
        var notification = await _notificationRepository.GetByIdAsync(request.NotificationId, cancellationToken);
        if (notification == null)
        {
            return Result.Failure<NotificationDto>("Notification not found.");
        }

        try
        {
            notification.MarkAsSent();
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var dto = NotificationMapper.ToDto(notification);
            return Result.Success(dto);
        }
        catch (InvalidOperationException ex)
        {
            return Result.Failure<NotificationDto>(ex.Message);
        }
        catch (Exception ex)
        {
            return Result.Failure<NotificationDto>($"Error marking notification as sent: {ex.Message}");
        }
    }
}


