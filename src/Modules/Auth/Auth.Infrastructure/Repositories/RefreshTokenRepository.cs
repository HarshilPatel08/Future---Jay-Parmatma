using Auth.Domain.Entities;
using Auth.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using SharedKernel.Interfaces;

namespace Auth.Infrastructure.Repositories;

public class RefreshTokenRepository : IRepository<RefreshToken>
{
    private readonly AuthDbContext _context;

    public RefreshTokenRepository(AuthDbContext context)
    {
        _context = context;
    }

    public async Task<RefreshToken?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.RefreshTokens
            .Include(rt => rt.User)
            .FirstOrDefaultAsync(rt => rt.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<RefreshToken>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.RefreshTokens
            .Include(rt => rt.User)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<RefreshToken>> FindAsync(System.Linq.Expressions.Expression<Func<RefreshToken, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _context.RefreshTokens
            .Include(rt => rt.User)
            .Where(predicate)
            .ToListAsync(cancellationToken);
    }

    public async Task<RefreshToken> AddAsync(RefreshToken entity, CancellationToken cancellationToken = default)
    {
        await _context.RefreshTokens.AddAsync(entity, cancellationToken);
        return entity;
    }

    public Task UpdateAsync(RefreshToken entity, CancellationToken cancellationToken = default)
    {
        _context.RefreshTokens.Update(entity);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(RefreshToken entity, CancellationToken cancellationToken = default)
    {
        _context.RefreshTokens.Remove(entity);
        return Task.CompletedTask;
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.RefreshTokens.AnyAsync(rt => rt.Id == id, cancellationToken);
    }
}


