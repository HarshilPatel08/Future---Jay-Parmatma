using Events.Domain.Entities;
using Events.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using SharedKernel.Interfaces;

namespace Events.Infrastructure.Repositories;

/// <summary>
/// Event repository implementation
/// </summary>
public class EventRepository : IRepository<Event>
{
    private readonly EventsDbContext _context;

    public EventRepository(EventsDbContext context)
    {
        _context = context;
    }

    public async Task<Event?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Events
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<Event>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Events
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Event>> FindAsync(System.Linq.Expressions.Expression<Func<Event, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _context.Events
            .Where(predicate)
            .ToListAsync(cancellationToken);
    }

    public async Task<Event> AddAsync(Event entity, CancellationToken cancellationToken = default)
    {
        await _context.Events.AddAsync(entity, cancellationToken);
        return entity;
    }

    public Task UpdateAsync(Event entity, CancellationToken cancellationToken = default)
    {
        _context.Events.Update(entity);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Event entity, CancellationToken cancellationToken = default)
    {
        _context.Events.Remove(entity);
        return Task.CompletedTask;
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Events.AnyAsync(e => e.Id == id, cancellationToken);
    }
}


