using Payments.Domain.Entities;
using Payments.Domain.Enums;
using Payments.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace Payments.Infrastructure.Persistence;

/// <summary>
/// Payments module DbContext - schema-per-module pattern
/// </summary>
public class PaymentsDbContext : DbContext
{
    public PaymentsDbContext(DbContextOptions<PaymentsDbContext> options) : base(options)
    {
    }

    public DbSet<Payment> Payments { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // Configure schema for Payments module
        modelBuilder.HasDefaultSchema("payments");
        
        // Configure Payment entity
        ConfigurePaymentEntity(modelBuilder);
    }

    private void ConfigurePaymentEntity(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Payment>(entity =>
        {
            // Table name
            entity.ToTable("Payments");

            // Primary key
            entity.HasKey(p => p.Id);

            // Concurrency token (row version)
            entity.Property(p => p.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();

            // Basic properties
            entity.Property(p => p.BookingId)
                .IsRequired();

            entity.Property(p => p.UserId)
                .IsRequired();

            entity.Property(p => p.Status)
                .HasConversion<string>()
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(p => p.Provider)
                .HasConversion<string>()
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(p => p.PaymentIntentId)
                .HasConversion(
                    v => v != null ? v.Value : null,
                    v => v != null ? PaymentIntentId.Create(v) : null)
                .HasMaxLength(500);

            // Money value object (owned entity)
            entity.OwnsOne(p => p.Amount, money =>
            {
                money.Property(m => m.Amount)
                    .HasColumnName("Amount")
                    .HasColumnType("decimal(18,2)")
                    .IsRequired();

                money.Property(m => m.Currency)
                    .HasColumnName("Currency")
                    .HasMaxLength(3)
                    .IsRequired();
            });

            // Timestamps
            entity.Property(p => p.CreatedAt)
                .IsRequired();

            entity.Property(p => p.UpdatedAt);

            entity.Property(p => p.CompletedAt);

            entity.Property(p => p.FailedAt);

            entity.Property(p => p.CancelledAt);

            entity.Property(p => p.RefundedAt);

            // Reasons
            entity.Property(p => p.FailureReason)
                .HasMaxLength(1000);

            entity.Property(p => p.CancellationReason)
                .HasMaxLength(1000);

            // Indexes
            entity.HasIndex(p => p.BookingId)
                .HasDatabaseName("IX_Payments_BookingId");

            entity.HasIndex(p => p.UserId)
                .HasDatabaseName("IX_Payments_UserId");

            entity.HasIndex(p => p.Status)
                .HasDatabaseName("IX_Payments_Status");

            entity.HasIndex(p => new { p.BookingId, p.Status })
                .HasDatabaseName("IX_Payments_BookingId_Status");

            entity.HasIndex(p => p.PaymentIntentId)
                .HasDatabaseName("IX_Payments_PaymentIntentId")
                .HasFilter("\"PaymentIntentId\" IS NOT NULL");

            // Ignore domain events
            entity.Ignore(p => p.DomainEvents);
        });
    }
}
