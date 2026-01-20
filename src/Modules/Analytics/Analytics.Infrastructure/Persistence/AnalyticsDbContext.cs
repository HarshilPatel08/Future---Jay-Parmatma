using Microsoft.EntityFrameworkCore;
using Analytics.Domain;

namespace Analytics.Infrastructure.Persistence;

/// <summary>
/// Analytics module DbContext - schema-per-module pattern
/// </summary>
public class AnalyticsDbContext : DbContext
{
    public AnalyticsDbContext(DbContextOptions<AnalyticsDbContext> options) : base(options)
    {
    }

    // DbSets will be added here when entities are created

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // Configure schema for Analytics module
        modelBuilder.HasDefaultSchema("analytics");
        
        // Entity configurations will be added here
    }
}

