using Microsoft.AspNetCore.Authorization;

namespace Auth.API.Extensions;

public static class AuthorizationExtensions
{
    public static IServiceCollection AddPermissionAuthorization(this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            // Events permissions
            options.AddPolicy("EventsApprove", policy => 
                policy.RequireClaim("permission", "events.approve"));
            
            options.AddPolicy("EventsCreate", policy => 
                policy.RequireClaim("permission", "events.create"));
            
            options.AddPolicy("EventsUpdate", policy => 
                policy.RequireClaim("permission", "events.update"));
            
            options.AddPolicy("EventsDelete", policy => 
                policy.RequireClaim("permission", "events.delete"));

            // Bookings permissions
            options.AddPolicy("BookingsCreate", policy => 
                policy.RequireClaim("permission", "bookings.create"));
            
            options.AddPolicy("BookingsReadOwn", policy => 
                policy.RequireClaim("permission", "bookings.read.own"));
            
            options.AddPolicy("BookingsReadAll", policy => 
                policy.RequireClaim("permission", "bookings.read.all"));
            
            options.AddPolicy("BookingsCancel", policy => 
                policy.RequireClaim("permission", "bookings.cancel"));

            // Payments permissions
            options.AddPolicy("PaymentsCreate", policy => 
                policy.RequireClaim("permission", "payments.create"));
            
            options.AddPolicy("PaymentsConfirm", policy => 
                policy.RequireClaim("permission", "payments.confirm"));
            
            options.AddPolicy("PaymentsCancel", policy => 
                policy.RequireClaim("permission", "payments.cancel"));
            
            options.AddPolicy("PaymentsRefund", policy => 
                policy.RequireClaim("permission", "payments.refund"));
            
            options.AddPolicy("PaymentsReadOwn", policy => 
                policy.RequireClaim("permission", "payments.read.own"));
            
            options.AddPolicy("PaymentsReadAll", policy => 
                policy.RequireClaim("permission", "payments.read.all"));

            // Organizers permissions
            options.AddPolicy("OrganizersVerify", policy => 
                policy.RequireClaim("permission", "organizers.verify"));
            
            options.AddPolicy("OrganizersRead", policy => 
                policy.RequireClaim("permission", "organizers.read"));

            // Analytics permissions
            options.AddPolicy("AnalyticsReadGlobal", policy => 
                policy.RequireClaim("permission", "analytics.read.global"));

            // Admin permissions
            options.AddPolicy("AdminFullAccess", policy => 
                policy.RequireClaim("permission", "admin.full.access"));
        });

        return services;
    }
}

