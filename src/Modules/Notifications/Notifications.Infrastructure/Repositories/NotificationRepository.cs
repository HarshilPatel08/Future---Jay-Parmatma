using Microsoft.EntityFrameworkCore;
using Notifications.Domain.Entities;
using Notifications.Domain.Enums;
using Notifications.Domain.Interfaces;
using Notifications.Infrastructure.Persistence;
using SharedKernel.Interfaces;

namespace Notifications.Infrastructure.Repositories;

public class NotificationRepository : INotificationRepository
{
    private readonly NotificationsDbContext _context;

    public NotificationRepository(NotificationsDbContext context)
    {
        _context = context;
    }

    public async Task<Notification?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Notifications
            .FirstOrDefaultAsync(n => n.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<Notification>> GetByUserIdAsync(
        Guid userId,
        NotificationType? typeFilter = null,
        bool? isReadFilter = null,
        int skip = 0,
        int take = 20,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Notifications
            .Where(n => n.UserId == userId);

        if (typeFilter.HasValue)
        {
            query = query.Where(n => n.Type == typeFilter.Value);
        }

        if (isReadFilter.HasValue)
        {
            query = query.Where(n => n.IsRead == isReadFilter.Value);
        }

        return await query
            .OrderByDescending(n => n.CreatedAt)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> CountByUserIdAsync(
        Guid userId,
        NotificationType? typeFilter = null,
        bool? isReadFilter = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Notifications
            .Where(n => n.UserId == userId);

        if (typeFilter.HasValue)
        {
            query = query.Where(n => n.Type == typeFilter.Value);
        }

        if (isReadFilter.HasValue)
        {
            query = query.Where(n => n.IsRead == isReadFilter.Value);
        }

        return await query.CountAsync(cancellationToken);
    }

    public async Task<IEnumerable<Notification>> GetPendingNotificationsAsync(
        NotificationType? typeFilter = null,
        int maxRetries = 3,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Notifications
            .Where(n => n.Status == NotificationStatus.Pending && n.RetryCount < maxRetries);

        if (typeFilter.HasValue)
        {
            query = query.Where(n => n.Type == typeFilter.Value);
        }

        return await query
            .OrderBy(n => n.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<Notification?> GetByIdForUserAsync(
        Guid notificationId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Notifications
            .FirstOrDefaultAsync(n => n.Id == notificationId && n.UserId == userId, cancellationToken);
    }

    public async Task AddAsync(Notification entity, CancellationToken cancellationToken = default)
    {
        await _context.Notifications.AddAsync(entity, cancellationToken);
    }

    public Task UpdateAsync(Notification entity, CancellationToken cancellationToken = default)
    {
        _context.Notifications.Update(entity);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Notification entity, CancellationToken cancellationToken = default)
    {
        _context.Notifications.Remove(entity);
        return Task.CompletedTask;
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Notifications.AnyAsync(n => n.Id == id, cancellationToken);
    }
}


