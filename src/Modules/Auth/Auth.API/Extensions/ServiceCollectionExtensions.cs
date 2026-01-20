using Auth.Application.Mappings;
using Auth.Domain.Entities;
using Auth.Domain.Interfaces;
using Auth.Infrastructure.Persistence;
using Auth.Infrastructure.Repositories;
using Auth.Infrastructure.Services;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SharedKernel.Interfaces;
using System.Reflection;

namespace Auth.API.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddAuthModule(this IServiceCollection services, IConfiguration configuration)
    {
        // Database
        services.AddDbContext<AuthDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("DefaultConnection"),
                npgsqlOptions => npgsqlOptions.MigrationsHistoryTable("__EFMigrationsHistory", "auth")));

        // Repositories
        services.AddScoped<IRepository<User>, UserRepository>();
        services.AddScoped<IRepository<Role>, RoleRepository>();
        services.AddScoped<IRepository<Permission>, PermissionRepository>();
        services.AddScoped<IRepository<RefreshToken>, RefreshTokenRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Services
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<ITokenGenerator, JwtTokenService>();
        services.AddScoped<IPermissionRegistry, PermissionRegistry>();

        // MediatR
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(RegisterCommand).Assembly));

        // FluentValidation
        services.AddValidatorsFromAssembly(typeof(RegisterCommand).Assembly);

        // AutoMapper
        services.AddAutoMapper(typeof(AuthMappingProfile));

        // JWT Authentication
        services.AddJwtAuthentication(configuration);

        // Authorization Policies
        services.AddPermissionAuthorization();

        // Add security services
        services.AddSecurityServices();
        services.AddHttpContextAccessor();

        return services;
    }
}

