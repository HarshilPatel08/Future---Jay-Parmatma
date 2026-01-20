namespace Events.Domain.Enums;

/// <summary>
/// Event lifecycle status
/// </summary>
public enum EventStatus
{
    Draft = 1,
    PendingApproval = 2,
    Approved = 3,
    Published = 4,
    Completed = 5,
    Cancelled = 6
}


