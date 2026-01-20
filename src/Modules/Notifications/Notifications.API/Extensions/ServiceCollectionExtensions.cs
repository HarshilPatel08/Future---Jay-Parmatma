using FluentValidation;
using MediatR;
using Notifications.Application.Commands.CreateNotification;
using Notifications.Infrastructure.Extensions;
using System.Reflection;

namespace Notifications.API.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddNotificationsModule(this IServiceCollection services, IConfiguration configuration)
    {
        // Infrastructure
        services.AddNotificationInfrastructure(configuration);

        // MediatR
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CreateNotificationCommand).Assembly));

        // FluentValidation
        services.AddValidatorsFromAssembly(typeof(CreateNotificationCommand).Assembly);

        return services;
    }
}


