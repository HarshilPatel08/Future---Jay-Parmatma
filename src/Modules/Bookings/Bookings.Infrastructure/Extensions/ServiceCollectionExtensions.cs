using Bookings.Domain.Entities;
using Bookings.Domain.Interfaces;
using Bookings.Infrastructure.Persistence;
using Bookings.Infrastructure.Repositories;
using Bookings.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using SharedKernel.Interfaces;
using StackExchange.Redis;

namespace Bookings.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddBookingInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Database
        services.AddDbContext<BookingsDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("DefaultConnection"),
                npgsqlOptions => npgsqlOptions.MigrationsHistoryTable("__EFMigrationsHistory", "bookings")));

        // Repositories
        services.AddScoped<IBookingRepository, BookingRepository>();
        services.AddScoped<IRepository<Booking>, BookingRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Redis for seat locking
        var redisConnectionString = configuration.GetConnectionString("Redis") ?? "localhost:6379";
        services.AddSingleton<IConnectionMultiplexer>(sp =>
            ConnectionMultiplexer.Connect(redisConnectionString));

        services.AddScoped<ISeatLockService, RedisSeatLockService>();

        return services;
    }
}


