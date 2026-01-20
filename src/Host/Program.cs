using Infrastructure.HealthChecks;
using Infrastructure.Middleware;
using Infrastructure.Resilience;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Observability.Logging;
using Observability.Metrics;
using Observability.Tracing;
using Prometheus;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog logging (must be first)
builder.AddSerilogLogging();

// Add OpenTelemetry tracing and metrics
builder.AddOpenTelemetry();

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add HTTP Context Accessor (for correlation ID and enrichers)
builder.Services.AddHttpContextAccessor();

// Add Redis
var redisConnectionString = builder.Configuration.GetConnectionString("Redis") ?? "localhost:6379";
builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
    ConnectionMultiplexer.Connect(redisConnectionString));

// Add Health Checks
builder.Services.AddHealthChecks()
    .AddCheck("self", () => HealthCheckResult.Healthy(), tags: new[] { "live" })
    .AddCheck<DatabaseHealthCheck>(
        "database",
        tags: new[] { "ready" },
        args: new[] { builder.Configuration.GetConnectionString("DefaultConnection") ?? "" })
    .AddCheck<RedisHealthCheck>(
        "redis",
        tags: new[] { "ready" });

// Add Stripe health check if configured
var stripeApiKey = builder.Configuration["Stripe:SecretKey"] ?? 
                   Environment.GetEnvironmentVariable("STRIPE_SECRET_KEY");
if (!string.IsNullOrEmpty(stripeApiKey))
{
    builder.Services.AddHealthChecks()
        .AddCheck<StripeHealthCheck>(
            "stripe",
            tags: new[] { "ready" },
            args: new[] { stripeApiKey });
}

// Add rate limiting
builder.Services.AddRateLimiter(options =>
{
    // Per-user rate limiting
    options.AddPolicy("PerUser", context =>
    {
        var userId = context.User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            return RateLimitPartition.GetFixedWindowLimiter(
                partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                factory: partition => new System.Threading.RateLimiting.FixedWindowRateLimiterOptions
                {
                    PermitLimit = 100,
                    Window = TimeSpan.FromMinutes(1)
                });
        }

        return RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: userId,
            factory: partition => new System.Threading.RateLimiting.FixedWindowRateLimiterOptions
            {
                PermitLimit = 200,
                Window = TimeSpan.FromMinutes(1)
            });
    });

    // Payment endpoints - stricter limits
    options.AddPolicy("PaymentEndpoints", context =>
    {
        var userId = context.User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            return RateLimitPartition.GetFixedWindowLimiter(
                partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                factory: partition => new System.Threading.RateLimiting.FixedWindowRateLimiterOptions
                {
                    PermitLimit = 10,
                    Window = TimeSpan.FromMinutes(1)
                });
        }

        return RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: userId,
            factory: partition => new System.Threading.RateLimiting.FixedWindowRateLimiterOptions
            {
                PermitLimit = 20,
                Window = TimeSpan.FromMinutes(1)
            });
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Correlation ID middleware (must be early)
app.UseCorrelationId();

// Global exception handling (must be early)
app.UseGlobalExceptionHandler();

// Security headers (must be early, before other middleware)
app.UseSecurityHeaders(options =>
{
    options.EnableHsts = !app.Environment.IsDevelopment();
    options.EnableContentSecurityPolicy = true;
});

// Input sanitization
app.UseInputSanitization();

// Metrics middleware
app.UseMiddleware<MetricsMiddleware>();

// Prometheus metrics endpoint
app.UseMetricServer();
app.UseHttpMetrics();

// Rate limiting
app.UseRateLimiter();

app.UseHttpsRedirection();

// Note: Authentication/Authorization middleware will be added when Auth module is integrated
// app.UseAuthentication();
// app.UseAuthorization();

app.MapControllers();

// Health check endpoints
app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("live"),
    ResponseWriter = HealthCheckResponseWriter.WriteResponse
});

app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready"),
    ResponseWriter = HealthCheckResponseWriter.WriteResponse
});

app.MapHealthChecks("/health", new HealthCheckOptions
{
    Predicate = _ => true,
    ResponseWriter = HealthCheckResponseWriter.WriteResponse
});

app.Run();
