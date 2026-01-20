# Organizer Dashboard / Event Management API Design

## Overview

This document explains the Organizer API design for event management endpoints.

---

## API Design Principles

### 1. Thin Controllers
- Controllers only handle HTTP concerns
- All business logic in MediatR handlers
- No authorization logic in controllers (ownership checked in Application layer)

### 2. Permission-Based Authorization
- Use ASP.NET Core policies
- Policies check permissions (not roles)
- Ownership enforced in Application layer handlers

### 3. Proper HTTP Status Codes
- `201 Created` - Resource created successfully
- `200 OK` - Successful GET/PUT/POST (state changes)
- `400 Bad Request` - Validation errors, business logic failures
- `404 Not Found` - Resource not found
- `401 Unauthorized` - Missing authentication
- `403 Forbidden` - Insufficient permissions

### 4. Error Handling
- ProblemDetails for consistent error responses
- FluentValidation errors automatically mapped
- Business logic errors returned as ProblemDetails

---

## Endpoint Specifications

### POST /api/organizer/events
**Purpose**: Create a new event

**Authorization**: 
- Policy: `EventsCreate`
- Requires authentication

**Request**: `CreateEventRequestDto`
**Response**: `EventDto` (201 Created)

**Behavior**:
- Creates event in Draft status
- Assigns organizer from JWT claims
- Invalidates public list cache
- Returns created event with location header

---

### PUT /api/organizer/events/{id}
**Purpose**: Update an event

**Authorization**:
- Policy: `EventsUpdate`
- Requires authentication
- Ownership checked in Application layer

**Request**: `UpdateEventRequestDto`
**Response**: `EventDto` (200 OK)

**Behavior**:
- Only updates Draft or PendingApproval events
- Ownership enforced in handler
- Invalidates cache if event was published
- Returns updated event

**Validation**:
- Event must exist
- User must be owner
- Event must be in Draft or PendingApproval status

---

### POST /api/organizer/events/{id}/submit
**Purpose**: Submit event for approval

**Authorization**:
- Policy: `EventsUpdate`
- Requires authentication
- Ownership checked in Application layer

**Request**: None (id in route)
**Response**: `EventDto` (200 OK)

**Behavior**:
- Changes status from Draft to PendingApproval
- Ownership enforced in handler
- Returns updated event

**Validation**:
- Event must exist
- User must be owner
- Event must be in Draft status

---

### POST /api/organizer/events/{id}/cancel
**Purpose**: Cancel an event

**Authorization**:
- Policy: `EventsUpdate`
- Requires authentication
- Ownership checked in Application layer

**Request**: `CancelEventRequestDto` (reason)
**Response**: `EventDto` (200 OK)

**Behavior**:
- Cancels Approved or Published events
- Ownership enforced in handler
- Invalidates cache if event was published
- Returns cancelled event

**Validation**:
- Event must exist
- User must be owner OR have approve permission
- Event must be in Approved or Published status

---

### GET /api/organizer/events
**Purpose**: Get organizer's events (paginated)

**Authorization**:
- Policy: `EventsCreate` (organizers who can create can view their own)
- Requires authentication

**Query Parameters**:
- `status` (EventStatus?, optional) - Filter by status
- `page` (int, default: 1)
- `pageSize` (int, default: 20, max: 100)

**Response**: `PagedResultDto<EventListItemDto>` (200 OK)

**Behavior**:
- Returns paginated list of organizer's events
- Filters by status if provided
- Ownership enforced (only returns organizer's events)
- Includes pagination metadata with totalCount

---

### GET /api/organizer/events/{id}
**Purpose**: Get specific event (organizer's own)

**Authorization**:
- Policy: `EventsCreate`
- Requires authentication
- Ownership checked in Application layer

**Response**: `EventDto` (200 OK)

**Behavior**:
- Returns event if user is owner OR has read permission
- Published events accessible to all (public)
- Non-published events require ownership/permission

---

## Permission Requirements

### Required Permissions

1. **events.create** - Create events
2. **events.update** - Update, submit, cancel events
3. **events.read** - Read events (used in Application layer)

**Note**: `events.read.own` mentioned in requirements but `events.read` is used in codebase. Application layer enforces ownership, so `events.read` is sufficient.

---

## Pagination Implementation

### GetEventsByOrganizerQuery Enhancement

**Current**: Returns `List<EventListItemDto>`
**Required**: Returns `PagedResultDto<EventListItemDto>`

**Changes Needed**:
1. Update query return type
2. Add pagination parameters (page, pageSize)
3. Calculate totalCount before pagination
4. Return PagedResultDto with metadata

---

## Cache Invalidation

### Already Implemented

- ✅ CreateEvent → Invalidates public list cache
- ✅ UpdateEvent → Invalidates event cache + public list cache
- ✅ PublishEvent → Invalidates public list cache + caches event
- ✅ CancelEvent → Removes event cache + invalidates public list cache

**No changes needed** - Cache invalidation already implemented.

---

## Error Handling

### Error Scenarios

1. **Event Not Found** → 404 Not Found
2. **Insufficient Permissions** → 400 Bad Request (handled in Application layer)
3. **Not Owner** → 400 Bad Request (handled in Application layer)
4. **Invalid Status Transition** → 400 Bad Request (domain validation)
5. **Validation Errors** → 400 Bad Request (FluentValidation)

---

## Summary

### Key Design Decisions:

1. ✅ **Thin Controllers**: MediatR handles all logic
2. ✅ **Permission-Based**: Policies check permissions
3. ✅ **Ownership in Application**: Never in controllers
4. ✅ **Pagination**: Standard pagination pattern
5. ✅ **Cache Invalidation**: Already implemented

### Enhancements Needed:

1. Add pagination to GetEventsByOrganizerQuery
2. Update return type to PagedResultDto
3. Ensure proper Swagger documentation
4. Verify all HTTP status codes

---

**Ready to implement?** This design ensures:
- ✅ Secure, permission-based access
- ✅ Proper pagination support
- ✅ Clean Architecture compliance
- ✅ Production-ready API


