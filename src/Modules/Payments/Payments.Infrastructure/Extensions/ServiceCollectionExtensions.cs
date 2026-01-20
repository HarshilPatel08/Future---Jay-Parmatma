using Payments.Application.Interfaces;
using Payments.Domain.Entities;
using Payments.Domain.Interfaces;
using Payments.Infrastructure.Persistence;
using Payments.Infrastructure.Repositories;
using Payments.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using SharedKernel.Interfaces;

namespace Payments.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddPaymentInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Database
        services.AddDbContext<PaymentsDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("DefaultConnection"),
                npgsqlOptions => npgsqlOptions.MigrationsHistoryTable("__EFMigrationsHistory", "payments")));

        // Repositories
        services.AddScoped<IPaymentRepository, PaymentRepository>();
        services.AddScoped<IRepository<Payment>, PaymentRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Payment Gateway
        // Determine provider from configuration (default: Stripe)
        var provider = configuration["Payment:Provider"] ?? "Stripe";
        
        if (provider.Equals("Stripe", StringComparison.OrdinalIgnoreCase))
        {
            services.AddScoped<IPaymentGateway, StripePaymentGateway>();
        }
        // TODO: Add other providers (PayPal, Razorpay) when implemented
        else
        {
            // Fallback to Stripe if provider not recognized
            services.AddScoped<IPaymentGateway, StripePaymentGateway>();
        }

        // Booking Service (integration with Booking module)
        services.AddScoped<IBookingService, BookingService>();

        return services;
    }
}

