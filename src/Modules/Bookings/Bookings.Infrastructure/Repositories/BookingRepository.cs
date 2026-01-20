using Bookings.Domain.Entities;
using Bookings.Domain.Interfaces;
using Bookings.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using SharedKernel.Interfaces;
using System.Linq.Expressions;

namespace Bookings.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for Booking aggregate
/// </summary>
public class BookingRepository : IBookingRepository
{
    private readonly BookingsDbContext _context;

    public BookingRepository(BookingsDbContext context)
    {
        _context = context;
    }

    public async Task<Booking?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Bookings
            .Include(b => b.Items)
            .FirstOrDefaultAsync(b => b.Id == id, cancellationToken);
    }

    public async Task<List<Booking>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Bookings
            .Include(b => b.Items)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Booking>> FindAsync(Expression<Func<Booking, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _context.Bookings
            .Include(b => b.Items)
            .Where(predicate)
            .ToListAsync(cancellationToken);
    }

    public async Task<Booking?> FirstOrDefaultAsync(Expression<Func<Booking, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _context.Bookings
            .Include(b => b.Items)
            .FirstOrDefaultAsync(predicate, cancellationToken);
    }

    public async Task<bool> ExistsAsync(Expression<Func<Booking, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _context.Bookings.AnyAsync(predicate, cancellationToken);
    }

    public async Task AddAsync(Booking entity, CancellationToken cancellationToken = default)
    {
        await _context.Bookings.AddAsync(entity, cancellationToken);
    }

    public Task UpdateAsync(Booking entity, CancellationToken cancellationToken = default)
    {
        _context.Bookings.Update(entity);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Booking entity, CancellationToken cancellationToken = default)
    {
        _context.Bookings.Remove(entity);
        return Task.CompletedTask;
    }

    public async Task<List<Booking>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _context.Bookings
            .Include(b => b.Items)
            .Where(b => b.UserId == userId)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Booking>> GetByEventIdAsync(Guid eventId, CancellationToken cancellationToken = default)
    {
        return await _context.Bookings
            .Include(b => b.Items)
            .Where(b => b.EventId == eventId)
            .ToListAsync(cancellationToken);
    }
}


