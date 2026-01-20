using Auth.Domain;
using Auth.Domain.Interfaces;

namespace Auth.Infrastructure.Services;

/// <summary>
/// Permission registry implementation
/// </summary>
public class PermissionRegistry : IPermissionRegistry
{
    public IReadOnlyCollection<string> GetAllPermissions()
    {
        return Permissions.GetAll();
    }

    public bool PermissionExists(string permissionName)
    {
        return Permissions.GetAll().Contains(permissionName, StringComparer.OrdinalIgnoreCase);
    }

    public IReadOnlyCollection<string> GetPermissionsForRole(string roleName)
    {
        // This will be populated from database during seeding
        // For now, return empty - will be implemented in seed data
        return Array.Empty<string>();
    }
}


