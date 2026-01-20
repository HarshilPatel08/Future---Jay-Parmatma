namespace Infrastructure.Audit;

/// <summary>
/// Repository for admin audit logs - read-only, immutable
/// </summary>
public interface IAdminAuditLogRepository
{
    Task<AdminAuditLog> CreateAsync(AdminAuditLog auditLog, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AdminAuditLog>> GetByActorIdAsync(Guid actorId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AdminAuditLog>> GetByTargetAsync(string targetType, Guid targetId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AdminAuditLog>> GetByActionAsync(string action, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AdminAuditLog>> GetRecentAsync(int count = 100, CancellationToken cancellationToken = default);
}


