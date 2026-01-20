using SharedKernel.Domain;

namespace Auth.Domain.Entities;

/// <summary>
/// Refresh token entity for token rotation and revocation
/// </summary>
public class RefreshToken : BaseEntity
{
    public Guid UserId { get; private set; }
    public string Token { get; private set; } = null!;
    public DateTime ExpiresAt { get; private set; }
    public DateTime? RevokedAt { get; private set; }
    public Guid? ReplacedByTokenId { get; private set; }
    
    // Navigation properties
    public User User { get; private set; } = null!;
    public RefreshToken? ReplacedByToken { get; private set; }
    
    private RefreshToken() { } // EF Core
    
    public RefreshToken(Guid userId, string token, DateTime expiresAt)
    {
        UserId = userId;
        Token = token;
        ExpiresAt = expiresAt;
    }
    
    public bool IsExpired => DateTime.UtcNow >= ExpiresAt;
    public bool IsRevoked => RevokedAt.HasValue;
    public bool IsActive => !IsExpired && !IsRevoked;
    
    public void Revoke(Guid? replacedByTokenId = null)
    {
        if (IsRevoked)
            return;
            
        RevokedAt = DateTime.UtcNow;
        ReplacedByTokenId = replacedByTokenId;
        MarkAsUpdated();
    }
}


