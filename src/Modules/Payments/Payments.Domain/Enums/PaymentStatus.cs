namespace Payments.Domain.Enums;

/// <summary>
/// Payment lifecycle states
/// </summary>
public enum PaymentStatus
{
    /// <summary>
    /// Payment initiated, awaiting confirmation
    /// </summary>
    Pending = 0,
    
    /// <summary>
    /// Payment successfully completed
    /// </summary>
    Completed = 1,
    
    /// <summary>
    /// Payment failed
    /// </summary>
    Failed = 2,
    
    /// <summary>
    /// Payment cancelled
    /// </summary>
    Cancelled = 3,
    
    /// <summary>
    /// Payment refunded
    /// </summary>
    Refunded = 4
}


