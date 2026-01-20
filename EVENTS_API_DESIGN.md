# Events Module - API Layer Design

## Overview

This document explains the API controller design and endpoint structure for the Events module.

---

## Controller Architecture

### Design Principles

1. **Thin Controllers**: Controllers only handle HTTP concerns, delegate to MediatR
2. **Permission-Based Authorization**: Use ASP.NET Core policies (not role checks)
3. **Separation of Concerns**: Public, Organizer, and Admin endpoints separated
4. **RESTful Design**: Proper HTTP verbs and status codes
5. **Error Handling**: ProblemDetails for consistent error responses

---

## Controller Structure

### 1. EventsController (Public)

**Purpose**: Public-facing endpoints for browsing events

**Base Route**: `/api/events`

**Endpoints:**
- `GET /api/events` - List published events with filters
- `GET /api/events/{id}` - Get published event details

**Authorization**: None (public access)

**Features:**
- Pagination support
- Filtering (date, city, category, search)
- Only returns Published events

### 2. OrganizerEventsController

**Purpose**: Event management for organizers

**Base Route**: `/api/organizer/events`

**Endpoints:**
- `POST /api/organizer/events` - Create new event
- `PUT /api/organizer/events/{id}` - Update event
- `POST /api/organizer/events/{id}/submit` - Submit for approval
- `POST /api/organizer/events/{id}/cancel` - Cancel event
- `GET /api/organizer/events` - List organizer's events

**Authorization**: 
- Requires authentication
- Permission: `events.create`, `events.update`
- Ownership enforced in Application layer

**Features:**
- Organizer can only manage their own events
- Status-based filtering (optional)

### 3. AdminEventsController

**Purpose**: Admin operations for event approval

**Base Route**: `/api/admin/events`

**Endpoints:**
- `GET /api/admin/events/pending` - List pending approval events
- `POST /api/admin/events/{id}/approve` - Approve event
- `POST /api/admin/events/{id}/reject` - Reject event

**Authorization**:
- Requires authentication
- Permission: `events.approve`

**Features:**
- Only shows events in PendingApproval status
- Admin notes/reasons supported

---

## Request/Response Models

### Public Endpoints

**GET /api/events**
- Query Parameters:
  - `startDate` (DateTime?, optional)
  - `endDate` (DateTime?, optional)
  - `city` (string?, optional)
  - `category` (EventCategory?, optional)
  - `searchTerm` (string?, optional)
  - `page` (int, default: 1)
  - `pageSize` (int, default: 20)
- Response: `List<EventListItemDto>` + pagination metadata

**GET /api/events/{id}**
- Response: `EventDto`

### Organizer Endpoints

**POST /api/organizer/events**
- Request: `CreateEventRequestDto`
- Response: `EventDto` (201 Created)

**PUT /api/organizer/events/{id}**
- Request: `UpdateEventRequestDto`
- Response: `EventDto` (200 OK)

**POST /api/organizer/events/{id}/submit**
- Response: `EventDto` (200 OK)

**POST /api/organizer/events/{id}/cancel**
- Request: `CancelEventRequestDto`
- Response: `EventDto` (200 OK)

**GET /api/organizer/events**
- Query Parameters:
  - `status` (EventStatus?, optional)
- Response: `List<EventListItemDto>`

### Admin Endpoints

**GET /api/admin/events/pending**
- Response: `List<EventDto>`

**POST /api/admin/events/{id}/approve**
- Request: `ApproveEventRequestDto`
- Response: `EventDto` (200 OK)

**POST /api/admin/events/{id}/reject**
- Request: `RejectEventRequestDto`
- Response: `EventDto` (200 OK)

---

## HTTP Status Codes

### Success Codes
- `200 OK` - Successful GET, PUT, POST (for state changes)
- `201 Created` - Successful POST (resource creation)
- `204 No Content` - Successful DELETE (if implemented)

### Error Codes
- `400 Bad Request` - Validation errors, invalid input
- `401 Unauthorized` - Missing/invalid authentication
- `403 Forbidden` - Insufficient permissions
- `404 Not Found` - Resource not found
- `409 Conflict` - Concurrency conflict (row version)
- `500 Internal Server Error` - Server errors

---

## Error Handling

### ProblemDetails Format

```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "traceId": "00-...",
  "errors": {
    "Title": ["Title is required."]
  }
}
```

### Implementation
- Use `ProblemDetails` from ASP.NET Core
- FluentValidation errors automatically mapped
- Custom error responses for business logic failures

---

## Authorization Policies

### Policy Registration

Policies already registered in Auth module:
- `EventsCreate` - Requires `events.create` permission
- `EventsUpdate` - Requires `events.update` permission
- `EventsApprove` - Requires `events.approve` permission

### Usage in Controllers

```csharp
[Authorize(Policy = "EventsCreate")]
public async Task<IActionResult> CreateEvent(...)
```

---

## Pagination

### Pagination Metadata

```json
{
  "data": [...],
  "pagination": {
    "page": 1,
    "pageSize": 20,
    "totalCount": 100,
    "totalPages": 5,
    "hasPrevious": false,
    "hasNext": true
  }
}
```

### Implementation
- Query parameters: `page`, `pageSize`
- Default: page=1, pageSize=20
- Max pageSize: 100 (enforced)

---

## User Context

### Getting Current User

From JWT claims:
- `ClaimTypes.NameIdentifier` - User ID (Guid)
- Used for organizer operations
- Passed to MediatR commands/queries

---

## Summary

### Key Design Decisions:

1. ✅ **Three Controllers**: Separation by user role/purpose
2. ✅ **Thin Controllers**: MediatR handles all business logic
3. ✅ **Permission-Based**: Policies check permissions, not roles
4. ✅ **RESTful**: Proper HTTP verbs and status codes
5. ✅ **Error Handling**: ProblemDetails for consistency
6. ✅ **Pagination**: Standard pagination pattern

### Benefits:

- **Clear Separation**: Public vs Organizer vs Admin concerns
- **Maintainability**: Thin controllers, easy to test
- **Security**: Permission-based authorization
- **Consistency**: Standard HTTP patterns
- **Scalability**: Ready for API versioning

---

**Ready to implement?** This design ensures:
- ✅ Clean Architecture compliance
- ✅ Secure, permission-based access
- ✅ Production-ready API structure
- ✅ Consistent error handling


