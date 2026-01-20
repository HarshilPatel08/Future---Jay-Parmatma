namespace Notifications.Domain.Enums;

/// <summary>
/// Notification status lifecycle
/// </summary>
public enum NotificationStatus
{
    /// <summary>
    /// Notification created but not yet sent
    /// </summary>
    Pending = 0,

    /// <summary>
    /// Notification successfully sent
    /// </summary>
    Sent = 1,

    /// <summary>
    /// Notification failed to send
    /// </summary>
    Failed = 2
}


