using Microsoft.AspNetCore.Authorization;

namespace Payments.API.Extensions;

public static class AuthorizationExtensions
{
    public static IServiceCollection AddPaymentAuthorization(this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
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
        });

        return services;
    }
}


