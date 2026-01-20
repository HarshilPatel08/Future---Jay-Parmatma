using Notifications.Domain.Entities;
using Notifications.Domain.Enums;
using SharedKernel.Interfaces;

namespace Notifications.Domain.Interfaces;

/// <summary>
/// Repository interface for Notification aggregate
/// </summary>
public interface INotificationRepository : IRepository<Notification>
{
    /// <summary>
    /// Get notifications for a user (paginated)
    /// </summary>
    Task<IEnumerable<Notification>> GetByUserIdAsync(
        Guid userId,
        NotificationType? typeFilter = null,
        bool? isReadFilter = null,
        int skip = 0,
        int take = 20,
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Count notifications for a user
    /// </summary>
    Task<int> CountByUserIdAsync(
        Guid userId,
        NotificationType? typeFilter = null,
        bool? isReadFilter = null,
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Get pending notifications ready to send
    /// </summary>
    Task<IEnumerable<Notification>> GetPendingNotificationsAsync(
        NotificationType? typeFilter = null,
        int maxRetries = 3,
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Get notification by ID for a specific user
    /// </summary>
    Task<Notification?> GetByIdForUserAsync(
        Guid notificationId,
        Guid userId,
        CancellationToken cancellationToken = default);
}


