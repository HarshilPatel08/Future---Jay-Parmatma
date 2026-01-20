# Events Module - Database Migration Guide

## Creating Initial Migration

To create the initial migration for the Events module, run:

```bash
cd src/Modules/Events/Events.Infrastructure
dotnet ef migrations add InitialEventsSchema --startup-project ../../Events.API/Events.API.csproj --context EventsDbContext
```

## Migration Details

The initial migration will create:

### Table: `events.Events`

**Columns:**
- `Id` (uuid, PK)
- `Title` (varchar(200), required)
- `Description` (varchar(5000), required)
- `Category` (varchar(50), required) - Enum as string
- `Status` (varchar(50), required) - Enum as string
- `Tags` (jsonb) - List<string> as JSON
- `OrganizerId` (uuid, required) - No FK (cross-module reference)
- `MaximumAttendees` (integer, required)
- `CurrentBookings` (integer, required, default 0)
- `Price` (decimal(18,2), required)
- `PublishedAt` (timestamp, nullable)
- `RejectionReason` (varchar(1000), nullable)
- `CancellationReason` (varchar(1000), nullable)
- `RowVersion` (bytea) - Concurrency token
- `CreatedAt` (timestamp, required)
- `UpdatedAt` (timestamp, nullable)

**Value Object Columns (Owned Entities):**

Location:
- `Location_Type` (varchar(50), required)
- `Location_OnlineUrl` (varchar(500), nullable)
- `Location_PlatformName` (varchar(100), nullable)
- `Location_Address` (varchar(500), nullable)
- `Location_City` (varchar(100), nullable)
- `Location_State` (varchar(100), nullable)
- `Location_Country` (varchar(100), nullable)
- `Location_PostalCode` (varchar(20), nullable)
- `Location_VenueName` (varchar(200), nullable)

Schedule:
- `Schedule_StartDateTime` (timestamp, required)
- `Schedule_EndDateTime` (timestamp, required)
- `Schedule_Timezone` (varchar(100), required)

### Indexes

1. `IX_Events_Status` - On `Status` column
2. `IX_Events_Category` - On `Category` column
3. `IX_Events_OrganizerId` - On `OrganizerId` column
4. `IX_Events_Schedule_StartDateTime` - On `Schedule_StartDateTime` column
5. `IX_Events_Status_StartDateTime` - Composite on `Status` and `Schedule_StartDateTime`
6. `IX_Events_Location_City` - On `Location_City` column

### Partial Index (Optional)

For better performance on city filtering, you can manually add a partial index in PostgreSQL:

```sql
CREATE INDEX IX_Events_Location_City_Partial 
ON events."Events" ("Location_City") 
WHERE "Location_Type" IN ('Offline', 'Hybrid');
```

## Applying Migration

```bash
dotnet ef database update --startup-project ../../Events.API/Events.API.csproj --context EventsDbContext
```

## Notes

- **Schema**: All tables are in `events` schema
- **Concurrency**: RowVersion is automatically managed by EF Core
- **Soft Delete**: Not implemented - use Status = Cancelled instead
- **Cross-Module**: OrganizerId has no FK constraint (cross-module reference)


