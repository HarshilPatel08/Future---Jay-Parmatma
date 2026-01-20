namespace Auth.Domain;

/// <summary>
/// Central permission registry - single source of truth for all permissions
/// </summary>
public static class Permissions
{
    // Events
    public const string EventsRead = "events.read";
    public const string EventsCreate = "events.create";
    public const string EventsUpdate = "events.update";
    public const string EventsDelete = "events.delete";
    public const string EventsApprove = "events.approve";

    // Bookings
    public const string BookingsCreate = "bookings.create";
    public const string BookingsReadOwn = "bookings.read.own";
    public const string BookingsReadAll = "bookings.read.all";
    public const string BookingsCancel = "bookings.cancel";

    // Payments
    public const string PaymentsCreate = "payments.create";
    public const string PaymentsConfirm = "payments.confirm";
    public const string PaymentsCancel = "payments.cancel";
    public const string PaymentsRefund = "payments.refund";
    public const string PaymentsReadOwn = "payments.read.own";
    public const string PaymentsReadAll = "payments.read.all";

    // Organizers
    public const string OrganizersVerify = "organizers.verify";
    public const string OrganizersRead = "organizers.read";

    // Analytics
    public const string AnalyticsReadOwn = "analytics.read.own";
    public const string AnalyticsReadGlobal = "analytics.read.global";

    // Admin
    public const string AdminFullAccess = "admin.full.access";
    public const string AdminUsersManage = "admin.users.manage";
    public const string AdminRolesManage = "admin.roles.manage";

    /// <summary>
    /// Gets all permissions as a list
    /// </summary>
    public static IReadOnlyCollection<string> GetAll()
    {
        return new[]
        {
            EventsRead,
            EventsCreate,
            EventsUpdate,
            EventsDelete,
            EventsApprove,
            BookingsCreate,
            BookingsReadOwn,
            BookingsReadAll,
            BookingsCancel,
            PaymentsCreate,
            PaymentsConfirm,
            PaymentsCancel,
            PaymentsRefund,
            PaymentsReadOwn,
            PaymentsReadAll,
            OrganizersVerify,
            OrganizersRead,
            AnalyticsReadOwn,
            AnalyticsReadGlobal,
            AdminFullAccess,
            AdminUsersManage,
            AdminRolesManage
        };
    }
}

