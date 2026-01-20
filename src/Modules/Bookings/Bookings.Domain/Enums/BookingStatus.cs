namespace Bookings.Domain.Enums;

/// <summary>
/// Booking lifecycle states
/// </summary>
public enum BookingStatus
{
    /// <summary>
    /// Initial state, seats being selected
    /// </summary>
    Draft = 0,
    
    /// <summary>
    /// Seats locked, awaiting payment confirmation
    /// </summary>
    Reserved = 1,
    
    /// <summary>
    /// Payment received, booking finalized
    /// </summary>
    Confirmed = 2,
    
    /// <summary>
    /// Booking cancelled, seats released
    /// </summary>
    Cancelled = 3
}


