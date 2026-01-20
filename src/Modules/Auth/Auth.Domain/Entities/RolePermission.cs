using SharedKernel.Domain;

namespace Auth.Domain.Entities;

/// <summary>
/// Many-to-many relationship between Role and Permission
/// </summary>
public class RolePermission : BaseEntity
{
    public Guid RoleId { get; private set; }
    public Guid PermissionId { get; private set; }
    
    // Navigation properties
    public Role Role { get; private set; } = null!;
    public Permission Permission { get; private set; } = null!;
    
    private RolePermission() { } // EF Core
    
    public RolePermission(Guid roleId, Guid permissionId)
    {
        RoleId = roleId;
        PermissionId = permissionId;
    }
}


