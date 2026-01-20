using Notifications.Application.DTOs;
using Notifications.Application.Mappings;
using Notifications.Domain.Interfaces;
using SharedKernel.Common;

namespace Notifications.Application.Queries.GetUserNotifications;

public class GetUserNotificationsQueryHandler : IRequestHandler<GetUserNotificationsQuery, Result<PagedResultDto<NotificationDto>>>
{
    private readonly INotificationRepository _notificationRepository;

    public GetUserNotificationsQueryHandler(INotificationRepository notificationRepository)
    {
        _notificationRepository = notificationRepository;
    }

    public async Task<Result<PagedResultDto<NotificationDto>>> Handle(GetUserNotificationsQuery request, CancellationToken cancellationToken)
    {
        try
        {
            // Validate pagination
            var page = request.Page < 1 ? 1 : request.Page;
            var pageSize = request.PageSize < 1 ? 20 : request.PageSize;
            if (pageSize > 100) pageSize = 100;

            var skip = (page - 1) * pageSize;

            // Get notifications
            var notifications = await _notificationRepository.GetByUserIdAsync(
                request.UserId,
                request.TypeFilter,
                request.IsReadFilter,
                skip,
                pageSize,
                cancellationToken);

            // Get total count
            var totalCount = await _notificationRepository.CountByUserIdAsync(
                request.UserId,
                request.TypeFilter,
                request.IsReadFilter,
                cancellationToken);

            // Map to DTOs
            var notificationDtos = notifications.Select(NotificationMapper.ToDto).ToList();

            // Calculate pagination metadata
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            var result = new PagedResultDto<NotificationDto>
            {
                Items = notificationDtos,
                Pagination = new PaginationMetadata
                {
                    Page = page,
                    PageSize = pageSize,
                    TotalCount = totalCount,
                    TotalPages = totalPages
                }
            };

            return Result.Success(result);
        }
        catch (Exception ex)
        {
            return Result.Failure<PagedResultDto<NotificationDto>>($"Error retrieving notifications: {ex.Message}");
        }
    }
}


