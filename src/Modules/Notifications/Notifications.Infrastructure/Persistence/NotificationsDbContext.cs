using Microsoft.EntityFrameworkCore;
using Notifications.Domain.Entities;
using Notifications.Domain.Enums;

namespace Notifications.Infrastructure.Persistence;

public class NotificationsDbContext : DbContext
{
    public NotificationsDbContext(DbContextOptions<NotificationsDbContext> options) : base(options)
    {
    }

    public DbSet<Notification> Notifications { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("notifications");

        ConfigureNotificationEntity(modelBuilder);

        base.OnModelCreating(modelBuilder);
    }

    private void ConfigureNotificationEntity(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Notification>();

        // Table name
        entity.ToTable("Notifications");

        // Primary key
        entity.HasKey(e => e.Id);

        // Properties
        entity.Property(e => e.UserId)
            .IsRequired();

        entity.Property(e => e.Type)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);

        entity.Property(e => e.Status)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);

        entity.Property(e => e.Title)
            .IsRequired()
            .HasMaxLength(200);

        entity.Property(e => e.Message)
            .IsRequired()
            .HasMaxLength(2000);

        entity.Property(e => e.EmailAddress)
            .HasMaxLength(255);

        entity.Property(e => e.RelatedEntityType)
            .HasMaxLength(100);

        entity.Property(e => e.RelatedEntityId);

        entity.Property(e => e.FailureReason)
            .HasMaxLength(1000);

        entity.Property(e => e.RetryCount)
            .HasDefaultValue(0);

        entity.Property(e => e.IsRead)
            .HasDefaultValue(false);

        // Indexes
        entity.HasIndex(e => e.UserId)
            .HasDatabaseName("IX_Notifications_UserId");

        entity.HasIndex(e => new { e.UserId, e.IsRead })
            .HasDatabaseName("IX_Notifications_UserId_IsRead");

        entity.HasIndex(e => new { e.UserId, e.Type })
            .HasDatabaseName("IX_Notifications_UserId_Type");

        entity.HasIndex(e => e.Status)
            .HasDatabaseName("IX_Notifications_Status");

        entity.HasIndex(e => new { e.Status, e.Type })
            .HasDatabaseName("IX_Notifications_Status_Type");

        entity.HasIndex(e => e.CreatedAt)
            .HasDatabaseName("IX_Notifications_CreatedAt");

        // Audit fields
        entity.Property(e => e.CreatedAt)
            .IsRequired();

        entity.Property(e => e.UpdatedAt);
    }
}
