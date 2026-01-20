using Bookings.Domain.Entities;
using Bookings.Domain.Enums;
using Bookings.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace Bookings.Infrastructure.Persistence;

/// <summary>
/// Bookings module DbContext - schema-per-module pattern
/// </summary>
public class BookingsDbContext : DbContext
{
    public BookingsDbContext(DbContextOptions<BookingsDbContext> options) : base(options)
    {
    }

    public DbSet<Booking> Bookings { get; set; } = null!;
    public DbSet<BookingItem> BookingItems { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // Configure schema for Bookings module
        modelBuilder.HasDefaultSchema("bookings");
        
        // Configure entities
        ConfigureBookingEntity(modelBuilder);
        ConfigureBookingItemEntity(modelBuilder);
    }

    private void ConfigureBookingEntity(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Booking>(entity =>
        {
            // Table name
            entity.ToTable("Bookings");

            // Primary key
            entity.HasKey(b => b.Id);

            // Concurrency token (row version)
            entity.Property(b => b.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();

            // Basic properties
            entity.Property(b => b.UserId)
                .IsRequired();

            entity.Property(b => b.EventId)
                .IsRequired();

            entity.Property(b => b.Status)
                .HasConversion<string>()
                .IsRequired()
                .HasMaxLength(50);

            // Money value object (owned entity)
            entity.OwnsOne(b => b.TotalAmount, money =>
            {
                money.Property(m => m.Amount)
                    .HasColumnName("TotalAmount")
                    .HasColumnType("decimal(18,2)")
                    .IsRequired();

                money.Property(m => m.Currency)
                    .HasColumnName("Currency")
                    .HasMaxLength(3)
                    .IsRequired();
            });

            // Timestamps
            entity.Property(b => b.CreatedAt)
                .IsRequired();

            entity.Property(b => b.UpdatedAt);

            entity.Property(b => b.ReservedUntil);

            entity.Property(b => b.ConfirmedAt);

            entity.Property(b => b.CancelledAt);

            entity.Property(b => b.CancellationReason)
                .HasMaxLength(500);

            // Relationships
            entity.HasMany(b => b.Items)
                .WithOne()
                .HasForeignKey("BookingId")
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes
            entity.HasIndex(b => b.UserId)
                .HasDatabaseName("IX_Bookings_UserId");

            entity.HasIndex(b => b.EventId)
                .HasDatabaseName("IX_Bookings_EventId");

            entity.HasIndex(b => b.Status)
                .HasDatabaseName("IX_Bookings_Status");

            entity.HasIndex(b => new { b.EventId, b.Status })
                .HasDatabaseName("IX_Bookings_EventId_Status");

            // Ignore domain events
            entity.Ignore(b => b.DomainEvents);
        });
    }

    private void ConfigureBookingItemEntity(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BookingItem>(entity =>
        {
            // Table name
            entity.ToTable("BookingItems");

            // Primary key
            entity.HasKey(bi => bi.Id);

            // Foreign key (shadow property)
            entity.Property<Guid>("BookingId")
                .IsRequired();

            // Basic properties
            entity.Property(bi => bi.SeatNumber)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(bi => bi.Row)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(bi => bi.Section)
                .HasMaxLength(50);

            // Money value object (owned entity)
            entity.OwnsOne(bi => bi.Price, money =>
            {
                money.Property(m => m.Amount)
                    .HasColumnName("Price")
                    .HasColumnType("decimal(18,2)")
                    .IsRequired();

                money.Property(m => m.Currency)
                    .HasColumnName("Currency")
                    .HasMaxLength(3)
                    .IsRequired();
            });

            // Timestamps
            entity.Property(bi => bi.CreatedAt)
                .IsRequired();

            entity.Property(bi => bi.UpdatedAt);

            // Indexes
            entity.HasIndex("BookingId")
                .HasDatabaseName("IX_BookingItems_BookingId");

            entity.HasIndex(bi => new { bi.Row, bi.SeatNumber })
                .HasDatabaseName("IX_BookingItems_Row_SeatNumber");
        });
    }
}
