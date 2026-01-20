using Notifications.Application.DTOs;
using Notifications.Application.Mappings;
using Notifications.Domain.Entities;
using Notifications.Domain.Interfaces;
using SharedKernel.Common;
using SharedKernel.Interfaces;

namespace Notifications.Application.Commands.CreateNotification;

public class CreateNotificationCommandHandler : IRequestHandler<CreateNotificationCommand, Result<NotificationDto>>
{
    private readonly INotificationRepository _notificationRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateNotificationCommandHandler(
        INotificationRepository notificationRepository,
        IUnitOfWork unitOfWork)
    {
        _notificationRepository = notificationRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<NotificationDto>> Handle(CreateNotificationCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var notification = new Notification(
                request.UserId,
                request.Type,
                request.Title,
                request.Message,
                request.EmailAddress,
                request.RelatedEntityType,
                request.RelatedEntityId);

            await _notificationRepository.AddAsync(notification, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var dto = NotificationMapper.ToDto(notification);
            return Result.Success(dto);
        }
        catch (Exception ex)
        {
            return Result.Failure<NotificationDto>($"Error creating notification: {ex.Message}");
        }
    }
}


