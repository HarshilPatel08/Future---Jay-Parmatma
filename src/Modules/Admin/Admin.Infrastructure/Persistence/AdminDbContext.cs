using Microsoft.EntityFrameworkCore;
using Admin.Domain;

namespace Admin.Infrastructure.Persistence;

/// <summary>
/// Admin module DbContext - schema-per-module pattern
/// </summary>
public class AdminDbContext : DbContext
{
    public AdminDbContext(DbContextOptions<AdminDbContext> options) : base(options)
    {
    }

    // DbSets will be added here when entities are created

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // Configure schema for Admin module
        modelBuilder.HasDefaultSchema("admin");
        
        // Entity configurations will be added here
    }
}

