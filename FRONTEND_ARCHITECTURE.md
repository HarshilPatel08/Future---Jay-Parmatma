# Frontend Architecture & Foundation - Design Document

## Overview

This document describes the frontend architecture for the Event Ticketing Platform, built with Next.js App Router, TypeScript, and modern React patterns.

---

## Tech Stack

- **Next.js 14** (App Router)
- **TypeScript**
- **Tailwind CSS**
- **React Query (TanStack Query)** - Server state management
- **Zod** - Schema validation
- **Stripe JS** - Payment processing
- **Axios** - HTTP client

---

## Folder Structure

```
frontend/
├── src/
│   ├── app/                    # Next.js App Router pages
│   │   ├── (public)/          # Public routes
│   │   ├── (user)/            # User routes
│   │   ├── (organizer)/        # Organizer routes
│   │   ├── (admin)/           # Admin routes
│   │   ├── layout.tsx         # Root layout
│   │   └── globals.css        # Global styles
│   ├── components/
│   │   ├── guards/            # Route guards
│   │   ├── layouts/           # Layout components
│   │   ├── loading/           # Loading states
│   │   └── providers/          # Context providers
│   ├── lib/
│   │   ├── api/               # API client
│   │   ├── auth/              # Auth service & context
│   │   ├── stripe/            # Stripe integration
│   │   └── logging/           # Frontend logging
│   └── types/                 # TypeScript types
├── public/                    # Static assets
├── package.json
├── tsconfig.json
├── tailwind.config.ts
└── next.config.js
```

---

## Architecture Principles

1. **API-First Design**: All business logic on backend
2. **Permission-Based**: No role assumptions, check permissions
3. **Type Safety**: Full TypeScript coverage
4. **Error Handling**: Centralized error handling
5. **Observability**: Correlation IDs, logging, error tracking

---

## 1. API Client

### Features

- **Correlation ID**: Automatic generation and propagation
- **Token Refresh**: Automatic refresh on 401
- **Error Handling**: Centralized error handling
- **Retry Logic**: Built into React Query
- **Type Safety**: Full TypeScript support

### Implementation

**Location**: `src/lib/api/client.ts`

**Key Features**:
- Axios-based HTTP client
- Request interceptor: Adds correlation ID and auth token
- Response interceptor: Handles 401 and token refresh
- Error handling: Converts to `ApiError` with status and details

**Correlation ID Flow**:
1. Generate UUID if not present
2. Add to request headers (`X-Correlation-Id`)
3. Store from response headers
4. Propagate across requests

---

## 2. Authentication

### Features

- **JWT Access Token**: Stored in sessionStorage
- **Refresh Token**: HttpOnly cookie (handled by backend)
- **Auto Refresh**: Automatic token refresh on 401
- **Auth Context**: React context for auth state
- **Permission Checks**: Permission-based authorization

### Implementation

**Auth Service** (`src/lib/auth/auth-service.ts`):
- Login/logout
- Token refresh
- User info retrieval
- Permission checks

**Auth Context** (`src/lib/auth/auth-context.tsx`):
- React context for auth state
- Hooks: `useAuth()`
- Permission helpers: `hasPermission()`, `hasAnyPermission()`, `hasAllPermissions()`

**Token Storage**:
- Access token: sessionStorage (in-memory)
- Refresh token: HttpOnly cookie (backend)

---

## 3. Route Protection

### Auth Guard

**Location**: `src/components/guards/auth-guard.tsx`

**Features**:
- Checks authentication status
- Redirects to login if not authenticated
- Shows loading state during check

**Usage**:
```tsx
<AuthGuard>
  <ProtectedPage />
</AuthGuard>
```

### Permission Guard

**Location**: `src/components/guards/permission-guard.tsx`

**Features**:
- Checks user permissions
- Supports single or multiple permissions
- `requireAll` flag for AND/OR logic
- Fallback UI for unauthorized access

**Usage**:
```tsx
<PermissionGuard permission="events.create">
  <CreateEventButton />
</PermissionGuard>

<PermissionGuard permissions={["events.approve"]} requireAll={false}>
  <AdminPanel />
</PermissionGuard>
```

---

## 4. State Management

### React Query

**Location**: `src/lib/api/query-client.ts`

**Configuration**:
- Stale time: 1 minute
- Cache time: 5 minutes
- Retry: 3 times with exponential backoff
- No retry on 4xx errors (except 401)

**Usage**:
```tsx
const { data, isLoading, error } = useQuery({
  queryKey: ['events', eventId],
  queryFn: () => apiClient.get<Event>(`/api/events/${eventId}`),
});
```

### Local State

- React `useState` for UI state
- React `useReducer` for complex state
- No global state library needed

---

## 5. Error Handling

### Error Boundary

**Location**: `src/components/error-boundary.tsx`

**Features**:
- Catches React errors
- Logs to error tracking service
- Shows fallback UI
- Reload option

**Usage**:
```tsx
<ErrorBoundary fallback={<CustomError />}>
  <App />
</ErrorBoundary>
```

### API Error Handling

- Centralized in API client
- Converts to `ApiError` class
- Includes status, title, detail, errors
- Automatic retry for transient errors

---

## 6. Loading States

### Skeleton Components

**Location**: `src/components/loading/skeleton.tsx`

**Components**:
- `Skeleton` - Generic skeleton
- `CardSkeleton` - Card placeholder
- `ListSkeleton` - List placeholder

**Usage**:
```tsx
{isLoading ? <ListSkeleton count={5} /> : <EventList events={data} />}
```

---

## 7. Stripe Integration

### Stripe Client

**Location**: `src/lib/stripe/stripe-client.ts`

**Features**:
- Stripe.js initialization
- Checkout session redirect
- Payment intent confirmation
- Error handling

**Usage**:
```tsx
import { confirmPayment } from '@/lib/stripe/stripe-client';

await confirmPayment(clientSecret);
```

---

## 8. Logging

### Logger

**Location**: `src/lib/logging/logger.ts`

**Features**:
- Correlation ID enrichment
- User ID enrichment
- Module extraction
- Console logging (dev)
- Service integration (prod)

**Usage**:
```tsx
import { logger } from '@/lib/logging/logger';

logger.info('Event created', { eventId });
logger.error('Payment failed', error, { paymentId });
```

---

## 9. Middleware

### Next.js Middleware

**Location**: `src/middleware.ts`

**Features**:
- Correlation ID generation
- Route protection
- Auth redirects
- Public route handling

**Routes**:
- Public: `/`, `/login`, `/register`
- Protected: All other routes

---

## 10. Base Layouts

### Base Layout

**Location**: `src/components/layouts/base-layout.tsx`

**Features**:
- Navigation bar
- User menu
- Logout functionality
- Responsive design

---

## Configuration

### Environment Variables

```env
NEXT_PUBLIC_API_URL=http://localhost:5000
NEXT_PUBLIC_STRIPE_PUBLISHABLE_KEY=pk_test_...
```

### Next.js Config

- React strict mode
- Environment variables
- TypeScript support

---

## Usage Examples

### Protected Route

```tsx
// app/(user)/dashboard/page.tsx
import { AuthGuard } from '@/components/guards/auth-guard';
import { BaseLayout } from '@/components/layouts/base-layout';

export default function DashboardPage() {
  return (
    <AuthGuard>
      <BaseLayout>
        <h1>Dashboard</h1>
      </BaseLayout>
    </AuthGuard>
  );
}
```

### Permission-Based UI

```tsx
import { PermissionGuard } from '@/components/guards/permission-guard';

<PermissionGuard permission="events.create">
  <button onClick={handleCreate}>Create Event</button>
</PermissionGuard>
```

### API Query

```tsx
import { useQuery } from '@tanstack/react-query';
import { apiClient } from '@/lib/api/client';

function EventList() {
  const { data, isLoading, error } = useQuery({
    queryKey: ['events'],
    queryFn: () => apiClient.get<Event[]>('/api/events'),
  });

  if (isLoading) return <ListSkeleton />;
  if (error) return <div>Error: {error.message}</div>;

  return <div>{/* Render events */}</div>;
}
```

---

## Security Considerations

1. **HttpOnly Cookies**: Refresh tokens in HttpOnly cookies
2. **XSS Protection**: No sensitive data in localStorage
3. **CSRF Protection**: SameSite cookies
4. **Permission Checks**: Always check permissions, never roles
5. **Input Validation**: Zod schemas for all inputs

---

## Performance Optimizations

1. **React Query Caching**: Reduces API calls
2. **Code Splitting**: Automatic with Next.js
3. **Image Optimization**: Next.js Image component
4. **Lazy Loading**: Dynamic imports for heavy components

---

## Summary

### Key Features:
- ✅ **Next.js App Router**: Modern routing
- ✅ **TypeScript**: Full type safety
- ✅ **React Query**: Server state management
- ✅ **Permission-Based**: No role assumptions
- ✅ **Correlation IDs**: Request tracing
- ✅ **Error Handling**: Centralized and robust
- ✅ **Stripe Integration**: Secure payments
- ✅ **Logging**: Frontend observability

### Benefits:
- **Type Safety**: Catch errors at compile time
- **Developer Experience**: Great DX with TypeScript and React Query
- **Security**: HttpOnly cookies, permission checks
- **Observability**: Correlation IDs, logging
- **Performance**: Caching, code splitting
- **Maintainability**: Clear structure, separation of concerns

---

**Ready for Development**: Frontend architecture is complete and ready for feature development.


