using Auth.Domain.Entities;
using Auth.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using SharedKernel.Interfaces;

namespace Auth.Infrastructure.Repositories;

public class PermissionRepository : IRepository<Permission>
{
    private readonly AuthDbContext _context;

    public PermissionRepository(AuthDbContext context)
    {
        _context = context;
    }

    public async Task<Permission?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Permissions.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<Permission>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Permissions.ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Permission>> FindAsync(System.Linq.Expressions.Expression<Func<Permission, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _context.Permissions.Where(predicate).ToListAsync(cancellationToken);
    }

    public async Task<Permission> AddAsync(Permission entity, CancellationToken cancellationToken = default)
    {
        await _context.Permissions.AddAsync(entity, cancellationToken);
        return entity;
    }

    public Task UpdateAsync(Permission entity, CancellationToken cancellationToken = default)
    {
        _context.Permissions.Update(entity);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Permission entity, CancellationToken cancellationToken = default)
    {
        _context.Permissions.Remove(entity);
        return Task.CompletedTask;
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Permissions.AnyAsync(p => p.Id == id, cancellationToken);
    }
}


