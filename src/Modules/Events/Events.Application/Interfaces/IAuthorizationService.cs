namespace Events.Application.Interfaces;

/// <summary>
/// Authorization service interface for permission checks
/// Implemented by Auth module
/// </summary>
public interface IAuthorizationService
{
    Task<bool> HasPermissionAsync(Guid userId, string permission, CancellationToken cancellationToken = default);
    Task<bool> IsEventOwnerAsync(Guid userId, Guid eventId, CancellationToken cancellationToken = default);
}


