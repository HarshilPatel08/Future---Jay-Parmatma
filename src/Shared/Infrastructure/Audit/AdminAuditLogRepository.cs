using Microsoft.EntityFrameworkCore;
using SharedKernel.Infrastructure.Persistence;

namespace Infrastructure.Audit;

/// <summary>
/// Repository implementation for admin audit logs
/// </summary>
public class AdminAuditLogRepository : IAdminAuditLogRepository
{
    private readonly AuditDbContext _context;

    public AdminAuditLogRepository(AuditDbContext context)
    {
        _context = context;
    }

    public async Task<AdminAuditLog> CreateAsync(AdminAuditLog auditLog, CancellationToken cancellationToken = default)
    {
        _context.Set<AdminAuditLog>().Add(auditLog);
        await _context.SaveChangesAsync(cancellationToken);
        return auditLog;
    }

    public async Task<IReadOnlyList<AdminAuditLog>> GetByActorIdAsync(Guid actorId, CancellationToken cancellationToken = default)
    {
        return await _context.Set<AdminAuditLog>()
            .Where(log => log.ActorId == actorId)
            .OrderByDescending(log => log.Timestamp)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<AdminAuditLog>> GetByTargetAsync(string targetType, Guid targetId, CancellationToken cancellationToken = default)
    {
        return await _context.Set<AdminAuditLog>()
            .Where(log => log.TargetType == targetType && log.TargetId == targetId)
            .OrderByDescending(log => log.Timestamp)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<AdminAuditLog>> GetByActionAsync(string action, CancellationToken cancellationToken = default)
    {
        return await _context.Set<AdminAuditLog>()
            .Where(log => log.Action == action)
            .OrderByDescending(log => log.Timestamp)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<AdminAuditLog>> GetRecentAsync(int count = 100, CancellationToken cancellationToken = default)
    {
        return await _context.Set<AdminAuditLog>()
            .OrderByDescending(log => log.Timestamp)
            .Take(count)
            .ToListAsync(cancellationToken);
    }
}

