using Microsoft.EntityFrameworkCore;
using Users.Domain;

namespace Users.Infrastructure.Persistence;

/// <summary>
/// Users module DbContext - schema-per-module pattern
/// </summary>
public class UsersDbContext : DbContext
{
    public UsersDbContext(DbContextOptions<UsersDbContext> options) : base(options)
    {
    }

    // DbSets will be added here when entities are created

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // Configure schema for Users module
        modelBuilder.HasDefaultSchema("users");
        
        // Entity configurations will be added here
    }
}

