# Admin / Sub-Admin Approval & Moderation API Design

## Overview

This document explains the Admin API design for approving or rejecting submitted events.

---

## API Design Principles

### 1. Thin Controllers
- Controllers only handle HTTP concerns
- All business logic in MediatR handlers
- Status validation in domain layer

### 2. Permission-Based Authorization
- Use ASP.NET Core policies
- Only `events.approve` permission required
- No role checks

### 3. Domain-Driven Validation
- Status validation in domain entity methods
- Only PendingApproval events can be approved/rejected
- Domain events raised automatically

### 4. Proper HTTP Status Codes
- `200 OK` - Successful operations
- `400 Bad Request` - Validation errors, invalid status
- `404 Not Found` - Resource not found

---

## Endpoint Specifications

### GET /api/admin/events/pending
**Purpose**: Get events pending approval (paginated)

**Authorization**: 
- Policy: `EventsApprove`
- Requires authentication

**Query Parameters**:
- `page` (int, default: 1)
- `pageSize` (int, default: 20, max: 100)

**Response**: `PagedResultDto<EventDto>` (200 OK)

**Behavior**:
- Returns paginated list of events with PendingApproval status
- Includes pagination metadata with totalCount
- Ordered by creation date (newest first)

---

### POST /api/admin/events/{id}/approve
**Purpose**: Approve an event

**Authorization**:
- Policy: `EventsApprove`
- Requires authentication

**Request**: `ApproveEventRequestDto` (optional AdminNotes)
**Response**: `EventDto` (200 OK)

**Behavior**:
- Changes status from PendingApproval to Approved
- Raises EventApprovedEvent domain event
- Returns approved event

**Validation**:
- Event must exist
- Event must be in PendingApproval status
- User must have `events.approve` permission

**Domain Event**:
- `EventApprovedEvent` raised automatically by domain method

**Cache**:
- No cache invalidation needed (event not public yet)

---

### POST /api/admin/events/{id}/reject
**Purpose**: Reject an event

**Authorization**:
- Policy: `EventsApprove`
- Requires authentication

**Request**: `RejectEventRequestDto` (required Reason)
**Response**: `EventDto` (200 OK)

**Behavior**:
- Changes status from PendingApproval to Draft
- Sets RejectionReason
- Raises EventRejectedEvent domain event
- Returns rejected event

**Validation**:
- Event must exist
- Event must be in PendingApproval status
- Reason must be provided (non-empty)
- User must have `events.approve` permission

**Domain Event**:
- `EventRejectedEvent` raised automatically by domain method

**Cache**:
- No cache invalidation needed (event not public)

---

## Domain Events

### EventApprovedEvent
**Raised**: When event.Approve() is called
**Properties**:
- EventId
- Title
- OrganizerId
- AdminNotes (optional)

**Handler**: Can be used for:
- Sending notification to organizer
- Analytics tracking
- Audit logging

### EventRejectedEvent
**Raised**: When event.Reject() is called
**Properties**:
- EventId
- Title
- OrganizerId
- Reason

**Handler**: Can be used for:
- Sending rejection notification to organizer
- Analytics tracking
- Audit logging

---

## Status Validation

### Approve Validation
- **Current Status**: Must be `PendingApproval`
- **New Status**: `Approved`
- **Validation**: In `Event.Approve()` method
- **Error**: `InvalidOperationException` if status invalid

### Reject Validation
- **Current Status**: Must be `PendingApproval`
- **New Status**: `Draft`
- **Validation**: In `Event.Reject()` method
- **Error**: `InvalidOperationException` if status invalid

---

## Pagination Implementation

### GetPendingEventsQuery Enhancement

**Current**: Returns `List<EventDto>`
**Required**: Returns `PagedResultDto<EventDto>`

**Changes Needed**:
1. Update query return type
2. Add pagination parameters (page, pageSize)
3. Calculate totalCount before pagination
4. Return PagedResultDto with metadata

---

## Error Handling

### Error Scenarios

1. **Event Not Found** → 404 Not Found
2. **Insufficient Permissions** → 400 Bad Request (handled in Application layer)
3. **Invalid Status** → 400 Bad Request (domain validation exception)
4. **Missing Rejection Reason** → 400 Bad Request (domain validation)

### Error Messages

- "Event not found." - Event doesn't exist
- "Insufficient permissions to approve/reject events." - Permission check failed
- "Only events in PendingApproval status can be approved/rejected." - Status validation failed
- "Rejection reason cannot be null or empty." - Missing required field

---

## Summary

### Key Design Decisions:

1. ✅ **Thin Controllers**: MediatR handles all logic
2. ✅ **Permission-Based**: Only `events.approve` permission
3. ✅ **Domain Validation**: Status checks in domain methods
4. ✅ **Domain Events**: Automatically raised by domain methods
5. ✅ **Pagination**: Standard pagination pattern

### Enhancements Needed:

1. Add pagination to GetPendingEventsQuery
2. Update return type to PagedResultDto
3. Enhance error handling for domain exceptions
4. Improve Swagger documentation
5. Add cache invalidation consideration (not needed for approval/rejection)

---

**Ready to implement?** This design ensures:
- ✅ Secure, permission-based access
- ✅ Proper domain validation
- ✅ Domain events for integration
- ✅ Production-ready API


