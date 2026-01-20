using SharedKernel.Domain;

namespace Auth.Domain.Entities;

/// <summary>
/// Role entity (USER, ORGANIZER, ADMIN, SUB_ADMIN)
/// </summary>
public class Role : BaseEntity, IAggregateRoot
{
    public string Name { get; private set; } = null!;
    public string Description { get; private set; } = string.Empty;
    
    // Navigation properties
    private readonly List<RolePermission> _rolePermissions = new();
    public IReadOnlyCollection<RolePermission> RolePermissions => _rolePermissions.AsReadOnly();
    
    private Role() { } // EF Core
    
    public Role(string name, string description = "")
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Role name cannot be null or empty.", nameof(name));
            
        Name = name.ToUpperInvariant();
        Description = description;
    }
    
    public void AddPermission(Permission permission)
    {
        if (_rolePermissions.Any(rp => rp.PermissionId == permission.Id))
            return;
            
        _rolePermissions.Add(new RolePermission(Id, permission.Id));
        MarkAsUpdated();
    }
    
    public void RemovePermission(Permission permission)
    {
        var rolePermission = _rolePermissions.FirstOrDefault(rp => rp.PermissionId == permission.Id);
        if (rolePermission != null)
        {
            _rolePermissions.Remove(rolePermission);
            MarkAsUpdated();
        }
    }
    
    public bool HasPermission(string permissionName)
    {
        return _rolePermissions.Any(rp => 
            rp.Permission != null && 
            rp.Permission.Name.Equals(permissionName, StringComparison.OrdinalIgnoreCase));
    }
}


