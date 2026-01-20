using SharedKernel.Domain;

namespace Auth.Domain.DomainEvents;

/// <summary>
/// Domain event raised when a user registers
/// </summary>
public class UserRegisteredEvent : IDomainEvent
{
    public Guid UserId { get; }
    public string Email { get; }
    public DateTime OccurredOn { get; }

    public UserRegisteredEvent(Guid userId, string email)
    {
        UserId = userId;
        Email = email;
        OccurredOn = DateTime.UtcNow;
    }
}


