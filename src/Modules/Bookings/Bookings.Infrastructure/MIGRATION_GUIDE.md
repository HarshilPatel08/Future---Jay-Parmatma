# Bookings Module - Database Migration Guide

## Creating Initial Migration

To create the initial migration for the Bookings module, run:

```bash
cd src/Modules/Bookings/Bookings.Infrastructure
dotnet ef migrations add InitialBookingsSchema --startup-project ../../Bookings.API/Bookings.API.csproj --context BookingsDbContext
```

## Migration Details

The initial migration will create:

### Table: `bookings.Bookings`

**Columns:**
- `Id` (uuid, PK)
- `UserId` (uuid, required)
- `EventId` (uuid, required)
- `Status` (varchar(50), required) - Enum as string
- `TotalAmount` (decimal(18,2), required) - Money value object amount
- `Currency` (varchar(3), required) - Money value object currency
- `ReservedUntil` (timestamp, nullable)
- `ConfirmedAt` (timestamp, nullable)
- `CancelledAt` (timestamp, nullable)
- `CancellationReason` (varchar(500), nullable)
- `RowVersion` (bytea) - Concurrency token
- `CreatedAt` (timestamp, required)
- `UpdatedAt` (timestamp, nullable)

**Indexes:**
1. `IX_Bookings_UserId` - On `UserId` column
2. `IX_Bookings_EventId` - On `EventId` column
3. `IX_Bookings_Status` - On `Status` column
4. `IX_Bookings_EventId_Status` - Composite on `EventId` and `Status`

### Table: `bookings.BookingItems`

**Columns:**
- `Id` (uuid, PK)
- `BookingId` (uuid, FK to Bookings, required) - Shadow property
- `SeatNumber` (varchar(50), required)
- `Row` (varchar(50), required)
- `Section` (varchar(50), nullable)
- `Price` (decimal(18,2), required) - Money value object amount
- `Currency` (varchar(3), required) - Money value object currency
- `CreatedAt` (timestamp, required)
- `UpdatedAt` (timestamp, nullable)

**Indexes:**
1. `IX_BookingItems_BookingId` - On `BookingId` column
2. `IX_BookingItems_Row_SeatNumber` - Composite on `Row` and `SeatNumber`

**Foreign Key:**
- `FK_BookingItems_Bookings_BookingId` - Cascade delete

## Applying Migration

```bash
dotnet ef database update --startup-project ../../Bookings.API/Bookings.API.csproj --context BookingsDbContext
```

## Notes

- **Schema**: All tables are in `bookings` schema
- **Concurrency**: RowVersion is automatically managed by EF Core
- **Cascade Delete**: BookingItems are automatically deleted when Booking is deleted
- **Value Objects**: Money is stored as owned entity with Amount and Currency columns
- **Cross-Module**: EventId has no FK constraint (cross-module reference)

## Redis Configuration

Seat locking requires Redis. Configure connection string in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "Redis": "localhost:6379"
  },
  "Booking": {
    "SeatLockDurationMinutes": "15"
  }
}
```

## Testing Seat Locking

After migration, test seat locking:

1. Lock seats: `LockSeatsAsync(eventId, seats, duration)`
2. Check lock: `IsSeatLockedAsync(eventId, seat)`
3. Extend lock: `ExtendLockAsync(eventId, seats, additionalTime)`
4. Unlock seats: `UnlockSeatsAsync(eventId, seats)`

Keys format: `booking:lock:{eventId}:{row}:{number}`


