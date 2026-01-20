using SharedKernel.Domain;

namespace Infrastructure.Audit;

/// <summary>
/// Admin audit log entry - immutable record of admin actions
/// </summary>
public class AdminAuditLog : BaseEntity
{
    public Guid ActorId { get; private set; } // Admin user ID
    public string ActorEmail { get; private set; } = null!;
    public string Action { get; private set; } = null!; // approve, reject, block, unblock, refund, etc.
    public string TargetType { get; private set; } = null!; // Event, User, Payment, Booking
    public Guid TargetId { get; private set; }
    public string? Reason { get; private set; }
    public string? AdditionalData { get; private set; } // JSON for extra context
    public string IpAddress { get; private set; } = null!;
    public string UserAgent { get; private set; } = null!;
    public DateTime Timestamp { get; private set; }

    // Private constructor for EF Core
    private AdminAuditLog() { }

    public AdminAuditLog(
        Guid actorId,
        string actorEmail,
        string action,
        string targetType,
        Guid targetId,
        string? reason,
        string? additionalData,
        string ipAddress,
        string userAgent)
    {
        Id = Guid.NewGuid();
        ActorId = actorId;
        ActorEmail = actorEmail;
        Action = action;
        TargetType = targetType;
        TargetId = targetId;
        Reason = reason;
        AdditionalData = additionalData;
        IpAddress = ipAddress;
        UserAgent = userAgent;
        Timestamp = DateTime.UtcNow;
    }
}


