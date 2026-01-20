using Microsoft.AspNetCore.Http;
using System.Text.Json;

namespace Infrastructure.Audit;

/// <summary>
/// Service for logging admin actions to audit log
/// </summary>
public interface IAdminAuditService
{
    Task LogActionAsync(
        Guid actorId,
        string actorEmail,
        string action,
        string targetType,
        Guid targetId,
        string? reason = null,
        object? additionalData = null,
        CancellationToken cancellationToken = default);
}

public class AdminAuditService : IAdminAuditService
{
    private readonly IAdminAuditLogRepository _repository;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AdminAuditService(
        IAdminAuditLogRepository repository,
        IHttpContextAccessor httpContextAccessor)
    {
        _repository = repository;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task LogActionAsync(
        Guid actorId,
        string actorEmail,
        string action,
        string targetType,
        Guid targetId,
        string? reason = null,
        object? additionalData = null,
        CancellationToken cancellationToken = default)
    {
        var httpContext = _httpContextAccessor.HttpContext;
        var ipAddress = httpContext?.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var userAgent = httpContext?.Request.Headers["User-Agent"].ToString() ?? "unknown";

        var additionalDataJson = additionalData != null
            ? JsonSerializer.Serialize(additionalData)
            : null;

        var auditLog = new AdminAuditLog(
            actorId,
            actorEmail,
            action,
            targetType,
            targetId,
            reason,
            additionalDataJson,
            ipAddress,
            userAgent);

        await _repository.CreateAsync(auditLog, cancellationToken);
    }
}


