using Infrastructure.Audit;
using Microsoft.EntityFrameworkCore;

namespace SharedKernel.Infrastructure.Persistence;

/// <summary>
/// Separate DbContext for audit logs to ensure immutability and isolation
/// </summary>
public class AuditDbContext : DbContext
{
    public AuditDbContext(DbContextOptions<AuditDbContext> options) : base(options)
    {
    }

    public DbSet<AdminAuditLog> AdminAuditLogs => Set<AdminAuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<AdminAuditLog>(entity =>
        {
            entity.ToTable("AdminAuditLogs", "audit");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.ActorId)
                .IsRequired();

            entity.Property(e => e.ActorEmail)
                .IsRequired()
                .HasMaxLength(256);

            entity.Property(e => e.Action)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(e => e.TargetType)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(e => e.TargetId)
                .IsRequired();

            entity.Property(e => e.Reason)
                .HasMaxLength(1000);

            entity.Property(e => e.AdditionalData)
                .HasColumnType("jsonb");

            entity.Property(e => e.IpAddress)
                .IsRequired()
                .HasMaxLength(45); // IPv6 max length

            entity.Property(e => e.UserAgent)
                .IsRequired()
                .HasMaxLength(500);

            entity.Property(e => e.Timestamp)
                .IsRequired();

            // Indexes for common queries
            entity.HasIndex(e => e.ActorId);
            entity.HasIndex(e => new { e.TargetType, e.TargetId });
            entity.HasIndex(e => e.Action);
            entity.HasIndex(e => e.Timestamp);

            // Prevent updates and deletes - audit logs are immutable
            entity.HasQueryFilter(e => true); // No soft delete needed - never delete
        });
    }
}


