# Events Module - Infrastructure Layer Design

## Overview

This document explains the EF Core mapping decisions and infrastructure implementation for the Events module.

---

## EF Core Mapping Decisions

### 1. Schema Configuration

**Schema**: `events`
- Each module has its own schema for isolation
- Enables future microservice extraction
- Clear separation of concerns

### 2. Event Entity Mapping

**Table Name**: `Events`

**Key Decisions:**
- **Primary Key**: `Id` (Guid) - Inherited from BaseEntity
- **Concurrency Token**: `RowVersion` (byte[]) - For optimistic concurrency
- **Soft Delete**: Not implemented (Cancelled events remain in database)
- **Domain Events**: Ignored (not persisted, handled in-memory)

### 3. Value Object Mappings

#### Location Value Object

**Strategy**: Owned Entity (EF Core Owned Entity)

**Mapping:**
- Stored as columns in `Events` table
- Columns prefixed with `Location_`:
  - `Location_Type` (string - enum as string)
  - `Location_OnlineUrl` (string, nullable)
  - `Location_PlatformName` (string, nullable)
  - `Location_Address` (string, nullable)
  - `Location_City` (string, nullable)
  - `Location_State` (string, nullable)
  - `Location_Country` (string, nullable)
  - `Location_PostalCode` (string, nullable)
  - `Location_VenueName` (string, nullable)

**Rationale:**
- Location is always part of Event aggregate
- No separate table needed
- Simplifies queries (no joins)
- Matches DDD aggregate boundary

#### EventSchedule Value Object

**Strategy**: Owned Entity

**Mapping:**
- Stored as columns in `Events` table
- Columns prefixed with `Schedule_`:
  - `Schedule_StartDateTime` (DateTime - UTC)
  - `Schedule_EndDateTime` (DateTime - UTC)
  - `Schedule_Timezone` (string - IANA timezone)

**Rationale:**
- Schedule is always part of Event
- UTC storage ensures consistency
- Timezone stored for display purposes

### 4. Enum Mappings

**Strategy**: Store as Strings

**Enums:**
- `EventStatus` → `Status` (string column)
- `EventCategory` → `Category` (string column)
- `LocationType` → `Location_Type` (string column)

**Rationale:**
- Readable in database
- Easy to query/debug
- PostgreSQL supports string enums well
- No performance impact for this use case

### 5. Collection Mapping

**Tags Collection**:
- Stored as JSON column (PostgreSQL `jsonb`)
- Type: `List<string>`

**Rationale:**
- Simple collection, no relationships
- JSON provides flexibility
- PostgreSQL jsonb is efficient

### 6. Indexes

**Performance Indexes:**

1. **Status Index**: `IX_Events_Status`
   - Column: `Status`
   - Purpose: Filter published events quickly

2. **StartDate Index**: `IX_Events_Schedule_StartDateTime`
   - Column: `Schedule_StartDateTime`
   - Purpose: Date range queries for public events

3. **City Index**: `IX_Events_Location_City`
   - Column: `Location_City`
   - Purpose: Location-based filtering
   - Partial: Only for Offline/Hybrid events

4. **Category Index**: `IX_Events_Category`
   - Column: `Category`
   - Purpose: Category filtering

5. **Organizer Index**: `IX_Events_OrganizerId`
   - Column: `OrganizerId`
   - Purpose: Get organizer's events

6. **Composite Index**: `IX_Events_Status_StartDateTime`
   - Columns: `Status`, `Schedule_StartDateTime`
   - Purpose: Optimize public events queries

### 7. Concurrency Handling

**Row Version (Optimistic Concurrency)**:
- Column: `RowVersion` (byte[])
- Type: `timestamp` in PostgreSQL (auto-updated)
- Purpose: Detect concurrent modifications

**Usage:**
- EF Core automatically checks row version on updates
- Throws `DbUpdateConcurrencyException` on conflict
- Application layer handles retry logic

### 8. Soft Delete

**Decision**: Not implemented
- Cancelled events remain in database
- Status field indicates cancellation
- Can be filtered by Status = Cancelled
- Historical data preserved

**Rationale:**
- Audit trail requirements
- Analytics on cancelled events
- Simpler than soft delete pattern
- Status already provides filtering

---

## Repository Implementation

### IEventRepository

**Interface**: Uses `IRepository<Event>` from SharedKernel

**Implementation**: `EventRepository`
- Inherits from generic repository pattern
- No custom methods needed (for now)
- Can extend later if needed

**Key Points:**
- No business logic
- Pure data access
- Uses DbContext for queries

---

## Unit of Work

**Implementation**: `UnitOfWork`
- Wraps EventsDbContext
- Implements `IUnitOfWork` from SharedKernel
- Transaction management
- SaveChangesAsync implementation

---

## Database Migrations

**Migration Strategy:**
- Initial migration creates Events table
- All indexes included
- Value objects as owned entities
- Enums as strings

**Migration Naming**: `InitialEventsSchema`

---

## Summary

### Key Design Decisions:

1. ✅ **Owned Entities** for Value Objects (Location, EventSchedule)
2. ✅ **String Storage** for Enums (readable, debuggable)
3. ✅ **JSON Storage** for Tags (flexible, simple)
4. ✅ **Strategic Indexes** for performance
5. ✅ **Row Version** for concurrency
6. ✅ **No Soft Delete** (use Status instead)
7. ✅ **Schema Isolation** (events schema)

### Benefits:

- **Performance**: Indexes optimize common queries
- **Maintainability**: Clear mapping, readable database
- **Scalability**: Can extract to microservice easily
- **Consistency**: UTC dates, proper concurrency handling

---

**Ready to implement?** This design ensures:
- ✅ Clean Architecture compliance
- ✅ Optimal performance
- ✅ Production-ready persistence
- ✅ Future microservice extraction ready


