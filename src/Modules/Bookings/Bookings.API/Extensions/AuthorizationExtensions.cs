using Microsoft.AspNetCore.Authorization;

namespace Bookings.API.Extensions;

public static class AuthorizationExtensions
{
    public static IServiceCollection AddBookingAuthorization(this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            // Bookings permissions
            options.AddPolicy("BookingsCreate", policy => 
                policy.RequireClaim("permission", "bookings.create"));
            
            options.AddPolicy("BookingsReadOwn", policy => 
                policy.RequireClaim("permission", "bookings.read.own"));
            
            options.AddPolicy("BookingsReadAll", policy => 
                policy.RequireClaim("permission", "bookings.read.all"));
            
            options.AddPolicy("BookingsCancel", policy => 
                policy.RequireClaim("permission", "bookings.cancel"));
        });

        return services;
    }
}


