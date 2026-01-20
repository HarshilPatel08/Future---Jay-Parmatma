using SharedKernel.Domain;

namespace Auth.Domain.Entities;

/// <summary>
/// Many-to-many relationship between User and Role
/// </summary>
public class UserRole : BaseEntity
{
    public Guid UserId { get; private set; }
    public Guid RoleId { get; private set; }
    
    // Navigation properties
    public User User { get; private set; } = null!;
    public Role Role { get; private set; } = null!;
    
    private UserRole() { } // EF Core
    
    public UserRole(Guid userId, Guid roleId)
    {
        UserId = userId;
        RoleId = roleId;
    }
}


