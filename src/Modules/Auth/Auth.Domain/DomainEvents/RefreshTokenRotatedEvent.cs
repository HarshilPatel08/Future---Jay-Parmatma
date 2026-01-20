using SharedKernel.Domain;

namespace Auth.Domain.DomainEvents;

/// <summary>
/// Domain event raised when a refresh token is rotated
/// </summary>
public class RefreshTokenRotatedEvent : IDomainEvent
{
    public Guid UserId { get; }
    public Guid OldTokenId { get; }
    public Guid NewTokenId { get; }
    public DateTime OccurredOn { get; }

    public RefreshTokenRotatedEvent(Guid userId, Guid oldTokenId, Guid newTokenId)
    {
        UserId = userId;
        OldTokenId = oldTokenId;
        NewTokenId = newTokenId;
        OccurredOn = DateTime.UtcNow;
    }
}


