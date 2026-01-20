using SharedKernel.Domain;

namespace Auth.Domain.Entities;

/// <summary>
/// Permission entity (events.read, events.create, etc.)
/// </summary>
public class Permission : BaseEntity, IAggregateRoot
{
    public string Name { get; private set; } = null!;
    public string Description { get; private set; } = string.Empty;
    
    private Permission() { } // EF Core
    
    public Permission(string name, string description = "")
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Permission name cannot be null or empty.", nameof(name));
            
        Name = name.ToLowerInvariant();
        Description = description;
    }
}


