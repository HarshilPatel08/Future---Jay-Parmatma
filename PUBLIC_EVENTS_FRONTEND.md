# Public Event Browsing - Frontend Implementation

## Overview

This document describes the frontend implementation for public event browsing pages, built using Next.js App Router, React Query, and the existing frontend architecture.

---

## Pages Implemented

### 1. `/events` - Event List Page

**Features**:
- Paginated event list
- Search, category, city, date range filters
- URL-synced filters (preserved in query params)
- Debounced search (500ms delay)
- Responsive grid layout
- Empty state
- Error handling

**Components**:
- `EventList` - Grid of event cards
- `EventCard` - Individual event card
- `EventFilters` - Filter controls
- `Pagination` - Pagination controls

---

### 2. `/events/[id]` - Event Detail Page

**Features**:
- Full event details
- SEO-friendly metadata
- OpenGraph tags
- Responsive layout
- Error handling
- Loading states

**Components**:
- Event detail view
- Booking CTA button
- Location display (online/offline)
- Date/time formatting

---

## Data Layer

### Zod Schemas

**Location**: `src/types/events.ts`

**Schemas**:
- `LocationSchema` - Location value object
- `EventScheduleSchema` - Event schedule
- `EventListItemSchema` - Event list item
- `EventSchema` - Full event details
- `PaginationMetadataSchema` - Pagination metadata
- `PagedEventListResultSchema` - Paginated result

**Enums**:
- `EventCategory` - Event categories
- `LocationType` - Location types
- `EventStatus` - Event statuses

---

### API Methods

**Location**: `src/lib/api/events-api.ts`

**Methods**:
- `getPublicEvents(params)` - Get paginated events
- `getPublicEvent(eventId)` - Get event by ID

**Features**:
- Zod validation
- Error logging
- Correlation ID propagation
- Type-safe responses

---

### React Query Hooks

**usePublicEvents** (`src/hooks/events/use-public-events.ts`):
- Fetches paginated event list
- Query key includes all filter params
- Stale time: 1 minute

**usePublicEvent** (`src/hooks/events/use-public-event.ts`):
- Fetches single event
- Enabled only when eventId provided
- Stale time: 5 minutes

---

## UI Components

### EventCard

**Location**: `src/components/events/event-card.tsx`

**Features**:
- Event title, category, date/time
- Location display (online/offline)
- Availability count
- Price display
- Clickable link to detail page
- Responsive design

---

### EventList

**Location**: `src/components/events/event-list.tsx`

**Features**:
- Grid layout (1/2/3 columns responsive)
- Loading skeleton
- Empty state
- Error handling

---

### EventFilters

**Location**: `src/components/events/event-filters.tsx`

**Features**:
- Search input (debounced)
- Category dropdown
- City input
- Start/End date inputs
- Clear filters button
- Responsive grid layout

---

### Pagination

**Location**: `src/components/events/pagination.tsx`

**Features**:
- Page numbers with ellipsis
- Previous/Next buttons
- Mobile-friendly
- Shows current page and total pages
- Disabled states

---

## URL Sync

### Query Parameters

**Supported Params**:
- `page` - Page number
- `pageSize` - Items per page
- `searchTerm` - Search query
- `city` - City filter
- `category` - Category filter (number)
- `startDate` - Start date (YYYY-MM-DD)
- `endDate` - End date (YYYY-MM-DD)

**Implementation**:
- Filters synced to URL on change
- URL params parsed on page load
- Pagination resets to page 1 when filters change
- Smooth scroll to top on page change

---

## SEO

### Metadata

**Event Detail Page**:
- Dynamic title: `{event.title} | Event Ticketing Platform`
- Description: First 160 characters of description
- OpenGraph tags
- Twitter card tags

**Note**: Since pages are client components, metadata is set via `<head>` tags. For better SEO, consider server components for metadata.

---

## Error Handling

### API Errors

- Centralized in API client
- Logged with correlation ID
- Displayed in UI with user-friendly messages
- Retry logic via React Query

### Component Errors

- Error boundaries catch React errors
- Fallback UI for failed loads
- Error messages displayed inline

---

## Loading States

### Skeletons

- `ListSkeleton` - For event list
- `CardSkeleton` - For event detail
- Shown during data fetching

---

## Performance Optimizations

1. **Debounced Search**: 500ms delay reduces API calls
2. **React Query Caching**: Reduces duplicate requests
3. **URL Sync**: Preserves state on refresh
4. **Lazy Loading**: Images loaded on demand
5. **Code Splitting**: Automatic with Next.js

---

## Usage Examples

### Using Event List Hook

```tsx
const { data, isLoading, error } = usePublicEvents({
  page: 1,
  pageSize: 20,
  searchTerm: 'music',
  category: EventCategory.Music,
});
```

### Using Event Detail Hook

```tsx
const { data: event, isLoading, error } = usePublicEvent(eventId);
```

---

## Configuration

### Environment Variables

```env
NEXT_PUBLIC_API_URL=http://localhost:5000
```

---

## Dependencies Added

- `date-fns` - Date formatting
- `zod` - Schema validation (already present)

---

## Summary

### Key Features:
- ✅ **Public Event List**: Paginated, filterable, searchable
- ✅ **Event Detail Page**: Full event information
- ✅ **URL Sync**: Filters preserved in query params
- ✅ **Debounced Search**: Optimized API calls
- ✅ **SEO Metadata**: OpenGraph and Twitter tags
- ✅ **Error Handling**: Comprehensive error states
- ✅ **Loading States**: Skeleton loaders
- ✅ **Type Safety**: Full TypeScript + Zod validation
- ✅ **Responsive Design**: Mobile-friendly layouts

### Benefits:
- **User Experience**: Fast, responsive, intuitive
- **SEO**: Search engine friendly
- **Performance**: Optimized API calls, caching
- **Maintainability**: Clean code, type-safe
- **Accessibility**: Semantic HTML, keyboard navigation

---

**Ready for Development**: Public event browsing is complete and ready for user testing.
