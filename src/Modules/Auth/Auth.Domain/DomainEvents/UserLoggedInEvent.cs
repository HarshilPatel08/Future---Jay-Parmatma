using SharedKernel.Domain;

namespace Auth.Domain.DomainEvents;

/// <summary>
/// Domain event raised when a user logs in
/// </summary>
public class UserLoggedInEvent : IDomainEvent
{
    public Guid UserId { get; }
    public string Email { get; }
    public DateTime OccurredOn { get; }

    public UserLoggedInEvent(Guid userId, string email)
    {
        UserId = userId;
        Email = email;
        OccurredOn = DateTime.UtcNow;
    }
}


