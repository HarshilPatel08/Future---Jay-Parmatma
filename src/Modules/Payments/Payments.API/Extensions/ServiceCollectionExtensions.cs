using Payments.Application.Interfaces;
using Payments.Infrastructure.Extensions;
using FluentValidation;
using MediatR;
using System.Reflection;

namespace Payments.API.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddPaymentsModule(this IServiceCollection services, IConfiguration configuration)
    {
        // Infrastructure
        services.AddPaymentInfrastructure(configuration);

        // Authorization Service (will be implemented by Auth module)
        // For now, create a placeholder - will be replaced when Auth module is integrated
        services.AddScoped<Payments.Application.Interfaces.IAuthorizationService, PlaceholderAuthorizationService>();

        // MediatR
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CreatePaymentIntentCommand).Assembly));

        // FluentValidation
        services.AddValidatorsFromAssembly(typeof(CreatePaymentIntentCommand).Assembly);

        // Add webhook replay protection
        services.AddSecurityServices();

        return services;
    }
}

// Placeholder implementation - will be replaced by Auth module integration
internal class PlaceholderAuthorizationService : Payments.Application.Interfaces.IAuthorizationService
{
    public Task<bool> HasPermissionAsync(Guid userId, string permission, CancellationToken cancellationToken = default)
    {
        // Placeholder - will be implemented by Auth module
        return Task.FromResult(false);
    }

    public Task<bool> IsPaymentOwnerAsync(Guid userId, Guid paymentId, CancellationToken cancellationToken = default)
    {
        // Placeholder - will be implemented by Auth module
        return Task.FromResult(false);
    }

    public Task<bool> IsBookingOwnerAsync(Guid userId, Guid bookingId, CancellationToken cancellationToken = default)
    {
        // Placeholder - will be implemented by Auth module
        return Task.FromResult(false);
    }
}

