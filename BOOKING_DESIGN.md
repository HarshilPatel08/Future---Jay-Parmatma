# Booking & Seat Management Module - Domain & Application Layers Design

## Overview

This document explains the design of the Booking module for high-concurrency seat-level booking with Redis locking and permission-based authorization.

---

## Domain Model Design

### Booking Aggregate Root

**Purpose**: Represents a user's booking for an event with one or more seats.

**Properties**:
- `Id` (Guid) - Unique identifier
- `UserId` (Guid) - User who made the booking
- `EventId` (Guid) - Event being booked
- `Status` (BookingStatus) - Current state of booking
- `TotalAmount` (Money) - Total cost of booking
- `Seats` (List<BookingItem>) - Collection of booked seats
- `CreatedAt` (DateTime) - When booking was created
- `ReservedUntil` (DateTime?) - Seat reservation expiry
- `ConfirmedAt` (DateTime?) - When booking was confirmed
- `CancelledAt` (DateTime?) - When booking was cancelled
- `CancellationReason` (string?) - Reason for cancellation

**Lifecycle States**:
1. **Draft** - Initial state, seats being selected
2. **Reserved** - Seats locked, awaiting payment confirmation
3. **Confirmed** - Payment received, booking finalized
4. **Cancelled** - Booking cancelled, seats released

**Business Rules**:
- Booking must have at least one seat
- TotalAmount = sum of all seat prices
- Only Draft/Reserved bookings can be cancelled
- Only Reserved bookings can be confirmed
- Booking expires if not confirmed within reservation window

---

### BookingItem Entity/Value Object

**Decision**: Entity (part of Booking aggregate)

**Reason**: 
- Needs identity for tracking individual seats
- May need to be updated independently (e.g., price changes)
- Part of Booking aggregate, not shared across aggregates

**Properties**:
- `SeatNumber` (string) - Seat identifier (e.g., "A12")
- `Row` (string) - Row identifier (e.g., "A")
- `Price` (Money) - Price for this seat
- `Section` (string?) - Optional section identifier

**Alternative Considered**: Value Object
- Simpler, but less flexible for future requirements
- Chose Entity for extensibility

---

### Money Value Object

**Purpose**: Represent monetary amounts with currency.

**Properties**:
- `Amount` (decimal) - Monetary amount
- `Currency` (string) - ISO currency code (e.g., "USD", "EUR")

**Validation**:
- Amount must be >= 0
- Currency must be valid ISO code (3 characters)

**Immutability**: Value object, immutable once created.

---

### Seat Value Object

**Purpose**: Represent a seat location.

**Properties**:
- `Row` (string) - Row identifier
- `Number` (string) - Seat number
- `Section` (string?) - Optional section

**Validation**:
- Row and Number must be non-empty

**Usage**: Used in BookingItem and for seat locking.

---

### BookingStatus Enum

**Values**:
- `Draft` - Initial state
- `Reserved` - Seats locked, awaiting payment
- `Confirmed` - Payment received, booking finalized
- `Cancelled` - Booking cancelled

**State Transitions**:
- Draft → Reserved (when seats locked)
- Reserved → Confirmed (after payment)
- Reserved → Cancelled (user cancellation or expiry)
- Draft → Cancelled (user cancellation)

---

## Domain Events

### BookingCreatedEvent
**Raised**: When booking is created (Draft → Reserved)
**Properties**: BookingId, UserId, EventId, TotalAmount, SeatCount

**Purpose**: 
- Trigger seat locking
- Send confirmation email
- Analytics tracking

### BookingConfirmedEvent
**Raised**: When booking is confirmed (Reserved → Confirmed)
**Properties**: BookingId, UserId, EventId, ConfirmedAt

**Purpose**:
- Send confirmation email
- Update event availability
- Analytics tracking

### BookingCancelledEvent
**Raised**: When booking is cancelled
**Properties**: BookingId, UserId, EventId, CancellationReason

**Purpose**:
- Release seat locks
- Send cancellation email
- Analytics tracking
- Refund processing (future)

---

## Domain Interfaces

### IBookingRepository
**Purpose**: Repository interface for Booking aggregate.

**Methods**:
- `GetByIdAsync(Guid id)` - Get booking by ID
- `GetByUserIdAsync(Guid userId)` - Get user's bookings
- `GetByEventIdAsync(Guid eventId)` - Get event's bookings
- `AddAsync(Booking booking)` - Add new booking
- `UpdateAsync(Booking booking)` - Update existing booking
- `FindAsync(Expression<Func<Booking, bool>> predicate)` - Find bookings

**Note**: Implementation in Infrastructure layer.

---

### ISeatLockService
**Purpose**: Redis-based seat locking service interface.

**Methods**:
- `LockSeatsAsync(Guid eventId, List<Seat> seats, TimeSpan lockDuration)` - Lock seats
- `UnlockSeatsAsync(Guid eventId, List<Seat> seats)` - Unlock seats
- `IsSeatLockedAsync(Guid eventId, Seat seat)` - Check if seat is locked
- `ExtendLockAsync(Guid eventId, List<Seat> seats, TimeSpan additionalTime)` - Extend lock

**Note**: Implementation in Infrastructure layer (Redis).

**Lock Strategy**:
- Key format: `seat:lock:{eventId}:{row}:{number}`
- TTL: 15 minutes (configurable)
- Atomic operations via Redis SETNX

---

## Application Layer Design

### Commands

#### CreateBookingCommand
**Purpose**: Create a new booking and reserve seats.

**Input**:
- `UserId` (Guid) - Current user
- `EventId` (Guid) - Event to book
- `Seats` (List<SeatDto>) - Seats to book

**Process**:
1. Validate user has `bookings.create` permission
2. Validate event exists and is Published
3. Validate event has capacity
4. Lock seats via Redis (atomic)
5. Calculate total amount
6. Create Booking aggregate (Draft → Reserved)
7. Save booking
8. Raise BookingCreatedEvent

**Validation**:
- User must have permission
- Event must exist and be Published
- Seats must be available
- At least one seat required
- Seats must be valid for event

**Error Handling**:
- Permission denied → 403 Forbidden
- Event not found → 404 Not Found
- Seats unavailable → 400 Bad Request
- Lock failure → 409 Conflict

---

#### ConfirmBookingCommand
**Purpose**: Confirm a booking after payment.

**Input**:
- `BookingId` (Guid) - Booking to confirm
- `UserId` (Guid) - Current user (for authorization)

**Process**:
1. Validate user owns booking or has permission
2. Validate booking is in Reserved status
3. Validate booking hasn't expired
4. Update booking status (Reserved → Confirmed)
5. Save booking
6. Raise BookingConfirmedEvent

**Validation**:
- Booking must exist
- Booking must be Reserved
- Booking must not be expired
- User must own booking

**Note**: Payment integration will call this command after successful payment.

---

#### CancelBookingCommand
**Purpose**: Cancel a booking and release seats.

**Input**:
- `BookingId` (Guid) - Booking to cancel
- `UserId` (Guid) - Current user
- `Reason` (string) - Cancellation reason

**Process**:
1. Validate user owns booking or has permission
2. Validate booking can be cancelled (Draft or Reserved)
3. Update booking status → Cancelled
4. Unlock seats via Redis
5. Save booking
6. Raise BookingCancelledEvent

**Validation**:
- Booking must exist
- Booking must be Draft or Reserved
- User must own booking or have `bookings.cancel` permission
- Reason required

---

### Queries

#### GetUserBookingsQuery
**Purpose**: Get paginated list of user's bookings.

**Input**:
- `UserId` (Guid) - Current user
- `Page` (int) - Page number
- `PageSize` (int) - Page size
- `StatusFilter` (BookingStatus?) - Optional status filter

**Output**: `PagedResultDto<BookingDto>`

**Authorization**: 
- Only returns bookings for the requesting user
- Checks `bookings.read.own` permission

---

#### GetEventBookingsQuery
**Purpose**: Get paginated list of bookings for an event (admin/organizer).

**Input**:
- `EventId` (Guid) - Event ID
- `UserId` (Guid) - Current user (for authorization)
- `Page` (int) - Page number
- `PageSize` (int) - Page size
- `StatusFilter` (BookingStatus?) - Optional status filter

**Output**: `PagedResultDto<BookingDto>`

**Authorization**:
- User must be event organizer or have admin permissions
- Checks `bookings.read.all` permission (future)

---

## DTOs

### BookingDto
- Id, UserId, EventId, Status, TotalAmount
- Seats (List<BookingItemDto>)
- CreatedAt, ReservedUntil, ConfirmedAt, CancelledAt
- CancellationReason

### BookingItemDto
- SeatNumber, Row, Section
- Price (MoneyDto)

### MoneyDto
- Amount, Currency

### CreateBookingRequestDto
- EventId, Seats (List<SeatDto>)

### SeatDto
- Row, Number, Section

### CancelBookingRequestDto
- Reason

---

## Authorization Strategy

### Permission Checks

**CreateBooking**:
- Requires: `bookings.create`
- Validates: User has permission

**ConfirmBooking**:
- Requires: User owns booking OR has admin permission
- Validates: Ownership or permission

**CancelBooking**:
- Requires: User owns booking OR `bookings.cancel` permission
- Validates: Ownership or permission

**GetUserBookings**:
- Requires: `bookings.read.own`
- Validates: Only returns user's own bookings

**GetEventBookings**:
- Requires: User is organizer OR admin permission
- Validates: Event ownership or permission

---

## Concurrency Handling

### Seat Locking (Redis)
- Atomic operations via Redis SETNX
- Lock duration: 15 minutes
- Automatic expiry
- Prevents double-booking

### Event Availability (Optimistic Concurrency)
- Uses Event.RowVersion
- Checks MaxAttendees before booking
- Handles concurrent booking attempts

---

## Design Decisions

### 1. BookingItem as Entity
**Reason**: Flexibility for future requirements (price changes, seat upgrades)

### 2. Money as Value Object
**Reason**: Immutability, type safety, currency support

### 3. Seat Locking via Redis
**Reason**: High performance, atomic operations, distributed locking

### 4. BookingStatus Enum
**Reason**: Clear state machine, prevents invalid transitions

### 5. Domain Events
**Reason**: Decoupled integration, notifications, analytics

### 6. Permission-Based Authorization
**Reason**: Flexible, scalable, follows Auth module pattern

---

## Summary

### Key Features:
- ✅ Seat-level booking with Redis locking
- ✅ Optimistic concurrency on event availability
- ✅ Permission-based authorization
- ✅ Domain events for integration
- ✅ Clean Architecture compliance
- ✅ High performance and scalability

### Next Steps:
- STEP 4B: Infrastructure layer (EF Core, Redis implementation)
- STEP 4C: API layer
- STEP 5: Payment integration

---

**Ready to implement?** This design ensures:
- ✅ Production-ready booking system
- ✅ High concurrency support
- ✅ Clean Architecture principles
- ✅ Future microservice readiness


