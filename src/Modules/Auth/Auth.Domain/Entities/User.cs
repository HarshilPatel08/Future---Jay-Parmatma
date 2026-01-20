using Auth.Domain.DomainEvents;
using Auth.Domain.ValueObjects;
using SharedKernel.Domain;

namespace Auth.Domain.Entities;

/// <summary>
/// User aggregate root entity
/// </summary>
public class User : BaseEntity, IAggregateRoot
{
    public Email Email { get; private set; } = null!;
    public PasswordHash PasswordHash { get; private set; } = null!;
    public bool EmailVerified { get; private set; }
    
    // Navigation properties
    private readonly List<UserRole> _userRoles = new();
    public IReadOnlyCollection<UserRole> UserRoles => _userRoles.AsReadOnly();
    
    private readonly List<RefreshToken> _refreshTokens = new();
    public IReadOnlyCollection<RefreshToken> RefreshTokens => _refreshTokens.AsReadOnly();
    
    // Domain events
    private readonly List<IDomainEvent> _domainEvents = new();
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();
    
    private User() { } // EF Core
    
    public User(Email email, PasswordHash passwordHash)
    {
        Email = email;
        PasswordHash = passwordHash;
        EmailVerified = false;
        
        _domainEvents.Add(new UserRegisteredEvent(Id, Email.Value));
    }
    
    public void VerifyEmail()
    {
        EmailVerified = true;
        MarkAsUpdated();
    }
    
    public void ChangePassword(PasswordHash newPasswordHash)
    {
        PasswordHash = newPasswordHash;
        MarkAsUpdated();
    }
    
    public void AddRole(Role role)
    {
        if (_userRoles.Any(ur => ur.RoleId == role.Id))
            return;
            
        _userRoles.Add(new UserRole(Id, role.Id));
        MarkAsUpdated();
    }
    
    public void RemoveRole(Role role)
    {
        var userRole = _userRoles.FirstOrDefault(ur => ur.RoleId == role.Id);
        if (userRole != null)
        {
            _userRoles.Remove(userRole);
            MarkAsUpdated();
        }
    }
    
    public void AddRefreshToken(RefreshToken refreshToken)
    {
        _refreshTokens.Add(refreshToken);
    }
    
    public void RevokeRefreshToken(Guid refreshTokenId)
    {
        var token = _refreshTokens.FirstOrDefault(rt => rt.Id == refreshTokenId);
        if (token != null)
        {
            token.Revoke();
        }
    }
    
    public void RevokeAllRefreshTokens()
    {
        foreach (var token in _refreshTokens.Where(rt => !rt.IsRevoked && !rt.IsExpired))
        {
            token.Revoke();
        }
    }
    
    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }
}


