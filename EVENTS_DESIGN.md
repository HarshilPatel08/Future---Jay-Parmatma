# Events Module - Domain & Application Design

## Overview

The Events module is the core domain that powers the event ticketing platform. It manages the complete lifecycle of events from creation to completion.

---

## Domain Layer Design

### 1. Event Aggregate Root

**Event Entity** - The main aggregate root containing:
- Basic Information: Title, Description, Category, Tags
- Organizer: Owner (User ID reference)
- Location: Location value object (Online/Offline/Hybrid)
- Scheduling: Start/End dates with timezone
- Capacity: Maximum attendees, current bookings count
- Status: EventStatus enum (lifecycle state)
- Pricing: Base price (simplified for now)
- Metadata: CreatedAt, UpdatedAt, PublishedAt, etc.

**Key Design Decisions:**
- **Aggregate Root**: Event is the aggregate root - all related entities are managed through it
- **Organizer Reference**: Stores UserId (not full User entity) - no cross-module entity references
- **Status Lifecycle**: Enforced via state machine pattern
- **Domain Events**: Raised for important state transitions

### 2. EventStatus Lifecycle

```
Draft → PendingApproval → Approved → Published → Completed
                                    ↓
                                 Cancelled (can happen at any approved+ state)
```

**States:**
- **Draft**: Event being created/edited by organizer
- **PendingApproval**: Submitted for admin review
- **Approved**: Approved by admin, ready to publish
- **Published**: Live and visible to public
- **Completed**: Event has ended
- **Cancelled**: Event cancelled (can happen from Approved/Published)

**State Transitions:**
- Draft → PendingApproval: `SubmitForApproval()`
- PendingApproval → Approved: `Approve()`
- PendingApproval → Draft: `Reject()` (returns to draft)
- Approved → Published: `Publish()`
- Published → Completed: `Complete()` (automatic or manual)
- Approved/Published → Cancelled: `Cancel()`

### 3. Location Value Object

**Location** - Represents event location:
- **Type**: Online, Offline, Hybrid
- **Online**: URL, platform name
- **Offline**: Address, City, State, Country, PostalCode, VenueName
- **Hybrid**: Both online and offline details

**Design:**
- Immutable value object
- Validation based on type
- Factory methods for each type

### 4. Event Category & Tags

**Category**: Enum or string (Music, Sports, Conference, etc.)
**Tags**: Collection of strings for searchability

### 5. Date/Time with Timezone

**EventSchedule** value object:
- StartDateTime (UTC)
- EndDateTime (UTC)
- Timezone (IANA timezone string)
- Local time conversion methods

### 6. Capacity Management

**Capacity**:
- MaximumAttendees: Total capacity
- CurrentBookings: Current number of bookings (will be updated by Bookings module via events)
- AvailableSpots: Calculated property

**Note**: No seat locking logic here - that belongs to Bookings module.

### 7. Domain Events

**EventCreated**: Raised when event is first created
**EventSubmittedForApproval**: Raised when submitted for approval
**EventApproved**: Raised when approved by admin
**EventRejected**: Raised when rejected (with reason)
**EventPublished**: Raised when published to public
**EventCancelled**: Raised when cancelled (with reason)

---

## Application Layer Design

### Commands

#### 1. CreateEvent
- **Input**: Title, Description, Category, Location, Schedule, Capacity, Price
- **Permission**: `events.create`
- **Handler**: Creates event in Draft status, assigns organizer
- **Validation**: Required fields, valid dates, capacity > 0

#### 2. UpdateEvent
- **Input**: EventId, Updated fields
- **Permission**: `events.update` + organizer ownership check
- **Handler**: Updates event (only if Draft or PendingApproval)
- **Validation**: Can't update published events

#### 3. SubmitEventForApproval
- **Input**: EventId
- **Permission**: `events.update` + organizer ownership
- **Handler**: Changes status to PendingApproval
- **Validation**: Must be in Draft status

#### 4. ApproveEvent
- **Input**: EventId, Admin notes (optional)
- **Permission**: `events.approve`
- **Handler**: Changes status to Approved
- **Validation**: Must be in PendingApproval status

#### 5. RejectEvent
- **Input**: EventId, Rejection reason
- **Permission**: `events.approve`
- **Handler**: Changes status back to Draft
- **Validation**: Must be in PendingApproval status

#### 6. PublishEvent
- **Input**: EventId
- **Permission**: `events.update` + organizer ownership
- **Handler**: Changes status to Published
- **Validation**: Must be in Approved status

#### 7. CancelEvent
- **Input**: EventId, Cancellation reason
- **Permission**: `events.update` + organizer ownership OR `events.approve`
- **Handler**: Changes status to Cancelled
- **Validation**: Must be in Approved or Published status

### Queries

#### 1. GetEventById
- **Input**: EventId
- **Permission**: Public if Published, otherwise `events.read` + ownership
- **Returns**: Event details

#### 2. GetEventsByOrganizer
- **Input**: OrganizerId, Status filter (optional)
- **Permission**: `events.read` + organizer ownership
- **Returns**: List of organizer's events

#### 3. GetPublicEvents
- **Input**: Filters (date range, city, category, search term)
- **Permission**: Public (no auth required)
- **Returns**: List of Published events matching filters

### DTOs

**Request DTOs:**
- CreateEventRequestDto
- UpdateEventRequestDto
- SubmitEventForApprovalRequestDto
- ApproveEventRequestDto
- RejectEventRequestDto
- PublishEventRequestDto
- CancelEventRequestDto

**Query DTOs:**
- GetPublicEventsQueryDto (with filters)

**Response DTOs:**
- EventDto (full event details)
- EventListItemDto (for lists)

### Authorization Service Integration

**IAuthorizationService** (from Auth module):
- `HasPermissionAsync(userId, permission)` - Check permission
- `IsEventOwnerAsync(userId, eventId)` - Check ownership (will be implemented later)

**Usage Pattern:**
```csharp
if (!await _authorizationService.HasPermissionAsync(userId, "events.approve"))
{
    return Result.Failure("Insufficient permissions");
}
```

---

## Key Design Principles

### 1. Clean Architecture
- Domain layer has NO dependencies (except SharedKernel)
- Application layer depends only on Domain + SharedKernel
- No Infrastructure references in Application

### 2. Permission-Based Authorization
- All commands check permissions (not roles)
- Permission checks via IAuthorizationService interface
- Ownership checks for organizer-specific operations

### 3. Domain-Driven Design
- Rich domain model with behavior
- Domain events for state changes
- Value objects for complex concepts (Location, EventSchedule)

### 4. State Machine Pattern
- EventStatus transitions are enforced
- Invalid transitions throw domain exceptions
- Clear business rules for each transition

### 5. No Cross-Module Coupling
- Events module doesn't know about Bookings, Payments, etc.
- Communication via domain events (future)
- User references via UserId (Guid), not User entity

---

## Implementation Plan

### Phase 1: Domain Layer
1. EventStatus enum
2. Location value object
3. EventSchedule value object
4. Event entity (aggregate root)
5. Domain events
6. Domain exceptions

### Phase 2: Application Layer
1. DTOs (Request/Response)
2. Commands + Handlers
3. Queries + Handlers
4. Validators (FluentValidation)
5. AutoMapper profiles
6. Authorization service interface

---

## Future Considerations

- **Bookings Integration**: Will update CurrentBookings via domain events
- **Payment Integration**: Will handle pricing/payment via events
- **Notifications**: Will send notifications on domain events
- **Analytics**: Will track event views/bookings via events

---

**Ready to implement?** This design ensures:
- ✅ Clean Architecture compliance
- ✅ Permission-based authorization
- ✅ Rich domain model
- ✅ No cross-module dependencies
- ✅ Production-ready structure


