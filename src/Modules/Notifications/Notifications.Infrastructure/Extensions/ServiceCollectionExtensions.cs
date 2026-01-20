using Microsoft.EntityFrameworkCore;
using Notifications.Domain.Interfaces;
using Notifications.Infrastructure.Interfaces;
using Notifications.Infrastructure.Persistence;
using Notifications.Infrastructure.Repositories;
using Notifications.Infrastructure.Services;
using SharedKernel.Interfaces;

namespace Notifications.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddNotificationInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Database
        services.AddDbContext<NotificationsDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("DefaultConnection"),
                npgsqlOptions => npgsqlOptions.MigrationsHistoryTable("__EFMigrationsHistory", "notifications")));

        // Repositories
        services.AddScoped<INotificationRepository, NotificationRepository>();
        services.AddScoped<IRepository<Notifications.Domain.Entities.Notification>, NotificationRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Email Sender
        // Determine provider from configuration (default: SMTP)
        var emailProvider = configuration["Email:Provider"] ?? "SMTP";

        if (emailProvider.Equals("SMTP", StringComparison.OrdinalIgnoreCase))
        {
            services.AddScoped<IEmailSender, SmtpEmailSender>();
        }
        // TODO: Add SendGrid implementation when needed
        else
        {
            // Fallback to SMTP if provider not recognized
            services.AddScoped<IEmailSender, SmtpEmailSender>();
        }

        // Notification Sender Service
        services.AddScoped<NotificationSenderService>();

        // Background service for processing pending notifications
        services.AddHostedService<Services.NotificationProcessingService>();

        return services;
    }
}

