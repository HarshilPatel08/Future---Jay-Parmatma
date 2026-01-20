using Bookings.Application.Interfaces;
using Bookings.Domain.Entities;
using Bookings.Domain.Interfaces;
using Bookings.Infrastructure.Extensions;
using Bookings.Infrastructure.Persistence;
using FluentValidation;
using MediatR;
using System.Reflection;

namespace Bookings.API.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddBookingsModule(this IServiceCollection services, IConfiguration configuration)
    {
        // Infrastructure
        services.AddBookingInfrastructure(configuration);

        // Authorization Service (will be implemented by Auth module)
        // For now, create a placeholder - will be replaced when Auth module is integrated
        services.AddScoped<Bookings.Application.Interfaces.IAuthorizationService, PlaceholderAuthorizationService>();

        // Event Service (will be implemented by Events module integration)
        // For now, create a placeholder - will be replaced when Events module is integrated
        services.AddScoped<Bookings.Application.Interfaces.IEventService, PlaceholderEventService>();

        // MediatR
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CreateBookingCommand).Assembly));

        // FluentValidation
        services.AddValidatorsFromAssembly(typeof(CreateBookingCommand).Assembly);

        return services;
    }
}

// Placeholder implementations - will be replaced by module integration
internal class PlaceholderAuthorizationService : Bookings.Application.Interfaces.IAuthorizationService
{
    public Task<bool> HasPermissionAsync(Guid userId, string permission, CancellationToken cancellationToken = default)
    {
        // Placeholder - will be implemented by Auth module
        return Task.FromResult(false);
    }

    public Task<bool> IsBookingOwnerAsync(Guid userId, Guid bookingId, CancellationToken cancellationToken = default)
    {
        // Placeholder - will be implemented by Auth module
        return Task.FromResult(false);
    }

    public Task<bool> IsEventOrganizerAsync(Guid userId, Guid eventId, CancellationToken cancellationToken = default)
    {
        // Placeholder - will be implemented by Auth module
        return Task.FromResult(false);
    }
}

internal class PlaceholderEventService : Bookings.Application.Interfaces.IEventService
{
    public Task<bool> EventExistsAsync(Guid eventId, CancellationToken cancellationToken = default)
    {
        // Placeholder - will be implemented by Events module integration
        return Task.FromResult(false);
    }

    public Task<bool> IsEventPublishedAsync(Guid eventId, CancellationToken cancellationToken = default)
    {
        // Placeholder - will be implemented by Events module integration
        return Task.FromResult(false);
    }

    public Task<int> GetAvailableCapacityAsync(Guid eventId, CancellationToken cancellationToken = default)
    {
        // Placeholder - will be implemented by Events module integration
        return Task.FromResult(0);
    }

    public Task<decimal> GetEventPriceAsync(Guid eventId, CancellationToken cancellationToken = default)
    {
        // Placeholder - will be implemented by Events module integration
        return Task.FromResult(0m);
    }
}


