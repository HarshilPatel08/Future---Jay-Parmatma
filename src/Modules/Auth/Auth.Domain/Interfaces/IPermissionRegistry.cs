namespace Auth.Domain.Interfaces;

/// <summary>
/// Central permission registry interface
/// </summary>
public interface IPermissionRegistry
{
    /// <summary>
    /// Gets all registered permissions
    /// </summary>
    IReadOnlyCollection<string> GetAllPermissions();

    /// <summary>
    /// Checks if a permission exists
    /// </summary>
    bool PermissionExists(string permissionName);

    /// <summary>
    /// Gets permissions for a role
    /// </summary>
    IReadOnlyCollection<string> GetPermissionsForRole(string roleName);
}


