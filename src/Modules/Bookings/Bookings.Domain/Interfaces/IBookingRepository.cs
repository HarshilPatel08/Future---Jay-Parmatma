using Bookings.Domain.Entities;
using SharedKernel.Interfaces;

namespace Bookings.Domain.Interfaces;

/// <summary>
/// Repository interface for Booking aggregate
/// </summary>
public interface IBookingRepository : IRepository<Booking>
{
    Task<List<Booking>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<List<Booking>> GetByEventIdAsync(Guid eventId, CancellationToken cancellationToken = default);
}


