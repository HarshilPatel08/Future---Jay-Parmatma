using Events.Domain.Entities;
using Events.Domain.Enums;
using Events.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Events.Infrastructure.Persistence;

/// <summary>
/// Events module DbContext - schema-per-module pattern
/// </summary>
public class EventsDbContext : DbContext
{
    public EventsDbContext(DbContextOptions<EventsDbContext> options) : base(options)
    {
    }

    public DbSet<Event> Events { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // Configure schema for Events module
        modelBuilder.HasDefaultSchema("events");
        
        // Configure Event entity
        ConfigureEventEntity(modelBuilder);
    }

    private void ConfigureEventEntity(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Event>(entity =>
        {
            // Table name
            entity.ToTable("Events");

            // Primary key
            entity.HasKey(e => e.Id);

            // Concurrency token (row version)
            entity.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();

            // Basic properties
            entity.Property(e => e.Title)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(e => e.Description)
                .IsRequired()
                .HasMaxLength(5000);

            // Enums as strings
            entity.Property(e => e.Category)
                .HasConversion(new EnumToStringConverter<EventCategory>())
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(e => e.Status)
                .HasConversion(new EnumToStringConverter<EventStatus>())
                .HasMaxLength(50)
                .IsRequired();

            // Tags as JSON
            entity.Property(e => e.Tags)
                .HasColumnType("jsonb")
                .HasConversion(
                    v => System.Text.Json.JsonSerializer.Serialize(v, (System.Text.Json.JsonSerializerOptions?)null),
                    v => System.Text.Json.JsonSerializer.Deserialize<List<string>>(v, (System.Text.Json.JsonSerializerOptions?)null) ?? new List<string>());

            // Organizer reference (no FK - cross-module)
            entity.Property(e => e.OrganizerId)
                .IsRequired();

            // Capacity and pricing
            entity.Property(e => e.MaximumAttendees)
                .IsRequired();

            entity.Property(e => e.CurrentBookings)
                .IsRequired()
                .HasDefaultValue(0);

            entity.Property(e => e.Price)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            // Optional dates
            entity.Property(e => e.PublishedAt)
                .IsRequired(false);

            entity.Property(e => e.RejectionReason)
                .HasMaxLength(1000)
                .IsRequired(false);

            entity.Property(e => e.CancellationReason)
                .HasMaxLength(1000)
                .IsRequired(false);

            // Ignore domain events (not persisted)
            entity.Ignore(e => e.DomainEvents);

            // Configure Location value object (owned entity)
            entity.OwnsOne(e => e.Location, location =>
            {
                location.Property(l => l.Type)
                    .HasConversion(new EnumToStringConverter<LocationType>())
                    .HasMaxLength(50)
                    .IsRequired()
                    .HasColumnName("Location_Type");

                location.Property(l => l.OnlineUrl)
                    .HasMaxLength(500)
                    .IsRequired(false)
                    .HasColumnName("Location_OnlineUrl");

                location.Property(l => l.PlatformName)
                    .HasMaxLength(100)
                    .IsRequired(false)
                    .HasColumnName("Location_PlatformName");

                location.Property(l => l.Address)
                    .HasMaxLength(500)
                    .IsRequired(false)
                    .HasColumnName("Location_Address");

                location.Property(l => l.City)
                    .HasMaxLength(100)
                    .IsRequired(false)
                    .HasColumnName("Location_City");

                location.Property(l => l.State)
                    .HasMaxLength(100)
                    .IsRequired(false)
                    .HasColumnName("Location_State");

                location.Property(l => l.Country)
                    .HasMaxLength(100)
                    .IsRequired(false)
                    .HasColumnName("Location_Country");

                location.Property(l => l.PostalCode)
                    .HasMaxLength(20)
                    .IsRequired(false)
                    .HasColumnName("Location_PostalCode");

                location.Property(l => l.VenueName)
                    .HasMaxLength(200)
                    .IsRequired(false)
                    .HasColumnName("Location_VenueName");
            });

            // Configure EventSchedule value object (owned entity)
            entity.OwnsOne(e => e.Schedule, schedule =>
            {
                schedule.Property(s => s.StartDateTime)
                    .IsRequired()
                    .HasColumnName("Schedule_StartDateTime");

                schedule.Property(s => s.EndDateTime)
                    .IsRequired()
                    .HasColumnName("Schedule_EndDateTime");

                schedule.Property(s => s.Timezone)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("Schedule_Timezone");
            });

            // Indexes for performance
            entity.HasIndex(e => e.Status)
                .HasDatabaseName("IX_Events_Status");

            entity.HasIndex(e => e.Category)
                .HasDatabaseName("IX_Events_Category");

            entity.HasIndex(e => e.OrganizerId)
                .HasDatabaseName("IX_Events_OrganizerId");

            entity.HasIndex(e => e.Schedule.StartDateTime)
                .HasDatabaseName("IX_Events_Schedule_StartDateTime");

            // Composite index for common query pattern (published events by date)
            entity.HasIndex(e => new { e.Status, e.Schedule.StartDateTime })
                .HasDatabaseName("IX_Events_Status_StartDateTime");

            // Partial index for city (only for offline/hybrid events)
            // Note: Partial indexes in EF Core require raw SQL for complex filters
            // This will be handled in migration if needed
            entity.HasIndex(e => e.Location.City)
                .HasDatabaseName("IX_Events_Location_City");
        });
    }
}
