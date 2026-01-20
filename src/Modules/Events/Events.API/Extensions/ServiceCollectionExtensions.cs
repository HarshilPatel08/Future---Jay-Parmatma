using Events.Application.Interfaces;
using Events.Domain.Entities;
using Events.Infrastructure.Persistence;
using Events.Infrastructure.Repositories;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SharedKernel.Interfaces;
using System.Reflection;

namespace Events.API.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddEventsModule(this IServiceCollection services, IConfiguration configuration)
    {
        // Database
        services.AddDbContext<EventsDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("DefaultConnection"),
                npgsqlOptions => npgsqlOptions.MigrationsHistoryTable("__EFMigrationsHistory", "events")));

        // Repositories
        services.AddScoped<IRepository<Event>, EventRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Authorization Service (will be implemented by Auth module)
        // For now, create a placeholder - will be replaced when Auth module is integrated
        services.AddScoped<IAuthorizationService, PlaceholderAuthorizationService>();

        // Cache Service (will be implemented by Infrastructure module)
        // For now, create a placeholder - will be replaced when Redis is configured
        services.AddScoped<ICacheService, PlaceholderCacheService>();

        // MediatR
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CreateEventCommand).Assembly));

        // FluentValidation
        services.AddValidatorsFromAssembly(typeof(CreateEventCommand).Assembly);

        // Add audit log services
        services.AddAuditLogServices();

        return services;
    }
}

// Placeholder implementation - will be replaced by Auth module integration
internal class PlaceholderAuthorizationService : IAuthorizationService
{
    public Task<bool> HasPermissionAsync(Guid userId, string permission, CancellationToken cancellationToken = default)
    {
        // Placeholder - will be implemented by Auth module
        return Task.FromResult(false);
    }

    public Task<bool> IsEventOwnerAsync(Guid userId, Guid eventId, CancellationToken cancellationToken = default)
    {
        // Placeholder - will be implemented by Auth module
        return Task.FromResult(false);
    }
}

// Placeholder cache service - will be replaced by Redis implementation
internal class PlaceholderCacheService : ICacheService
{
    public Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default) where T : class
    {
        return Task.FromResult<T?>(null); // Always cache miss
    }

    public Task SetAsync<T>(string key, T value, TimeSpan? expiration = null, CancellationToken cancellationToken = default) where T : class
    {
        return Task.CompletedTask; // No-op
    }

    public Task RemoveAsync(string key, CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask; // No-op
    }

    public Task RemoveByPatternAsync(string pattern, CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask; // No-op
    }

    public Task<bool> ExistsAsync(string key, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(false); // Always false
    }
}

