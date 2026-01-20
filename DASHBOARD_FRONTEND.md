# User Dashboard (Bookings & Payments) - Frontend Implementation

## Overview

This document describes the frontend implementation for the user dashboard, allowing authenticated users to view and manage their bookings and payments.

---

## Pages Implemented

### 1. `/dashboard` - Dashboard Home

**Features**:
- Summary cards:
  - Total bookings count
  - Upcoming events count
  - Completed payments count
- Recent bookings list (last 5)
- Quick links to bookings and payments
- Loading states with skeletons

**Authentication**:
- Requires authentication (`AuthGuard`)

---

### 2. `/dashboard/bookings` - Bookings List

**Features**:
- Paginated list of user's bookings
- Filter tabs: All, Reserved, Confirmed, Cancelled
- Display: Booking ID, status badge, seats count, total price, created date
- Links to booking details
- Empty state with action button
- Error handling

**Authentication**:
- Requires authentication (`AuthGuard`)
- Requires `bookings.read.own` permission (`PermissionGuard`)

---

### 3. `/dashboard/bookings/[id]` - Booking Details

**Features**:
- Full booking information
- Status timeline (Created, Reserved, Confirmed, Cancelled)
- Selected seats list with pricing
- Event link
- Total amount display
- Actions:
  - Proceed to Payment (if Reserved)
  - Cancel Booking (if Reserved or Draft)
  - View Full Details
- Error handling and confirmation dialogs

**Authentication**:
- Requires authentication (`AuthGuard`)
- Requires `bookings.read.own` permission (`PermissionGuard`)

---

### 4. `/dashboard/payments` - Payments List

**Features**:
- Paginated list of user's payments
- Filter tabs: All, Pending, Completed, Failed, Refunded
- Display: Payment ID, status badge, amount, provider, created date
- Links to payment details
- Empty state
- Error handling

**Authentication**:
- Requires authentication (`AuthGuard`)
- Requires `payments.read.own` permission (`PermissionGuard`)

---

### 5. `/dashboard/payments/[id]` - Payment Details

**Features**:
- Full payment information
- Status timeline (Created, Completed, Failed, Refunded)
- Linked booking
- Payment intent ID (if available)
- Amount and provider display
- Refund request button (if eligible)
- Error handling

**Authentication**:
- Requires authentication (`AuthGuard`)
- Requires `payments.read.own` permission (`PermissionGuard`)

---

## Data Layer

### React Query Hooks

**useUserBookings** (`src/hooks/bookings/use-user-bookings.ts`):
- Fetches paginated list of user's bookings
- Supports status filtering
- 30-second stale time

**useUserPayments** (`src/hooks/payments/use-user-payments.ts`):
- Fetches paginated list of user's payments
- Supports status filtering
- 30-second stale time

---

### API Methods

**bookingsApi.getUserBookings** (`src/lib/api/bookings-api.ts`):
- GET /api/bookings with query params
- Supports status, page, pageSize filters

**paymentsApi.getUserPayments** (`src/lib/api/payments-api.ts`):
- GET /api/payments/my with query params
- Supports status, page, pageSize filters

---

## UI Components

### SummaryCard Component

**Location**: `src/components/dashboard/summary-card.tsx`

**Features**:
- Displays title, value, optional icon
- Optional trend indicator
- Loading skeleton state
- Responsive design

---

### StatusBadge Component

**Location**: `src/components/dashboard/status-badge.tsx`

**Features**:
- Color-coded status badges
- Supports booking and payment statuses
- Accessible styling

**Status Colors**:
- Booking: Draft (gray), Reserved (yellow), Confirmed (green), Cancelled (red)
- Payment: Pending (yellow), Completed (green), Failed (red), Cancelled (gray), Refunded (blue)

---

### FilterTabs Component

**Location**: `src/components/dashboard/filter-tabs.tsx`

**Features**:
- Tab-based filtering
- Active tab highlighting
- Optional count badges
- Accessible navigation

---

### EmptyState Component

**Location**: `src/components/dashboard/empty-state.tsx`

**Features**:
- Title and description
- Optional action button
- Optional icon
- Centered layout

---

## Features

### Dashboard Home

**Summary Cards**:
- Total Bookings: Count of all bookings
- Upcoming Events: Count of Reserved/Confirmed bookings
- Completed Payments: Count of all payments

**Recent Bookings**:
- Last 5 bookings
- Quick preview with status badge
- Link to full bookings list

---

### Bookings Management

**List View**:
- Paginated results (20 per page)
- Status filtering
- Quick preview of booking details
- Direct links to booking details

**Detail View**:
- Complete booking information
- Status timeline visualization
- Seat list with individual pricing
- Conditional actions based on status

---

### Payments Management

**List View**:
- Paginated results (20 per page)
- Status filtering
- Quick preview of payment details
- Direct links to payment details

**Detail View**:
- Complete payment information
- Status timeline visualization
- Linked booking reference
- Refund eligibility check

---

## UX Features

### Loading States

- Skeleton loaders for cards and lists
- Loading spinners for actions
- Disabled states during mutations

---

### Error Handling

- Error banners with messages
- Fallback UI for failed requests
- Retry mechanisms via React Query

---

### Empty States

- Friendly messages
- Action buttons to create content
- Clear call-to-actions

---

### Mobile-Friendly

- Responsive grid layouts
- Touch-friendly buttons
- Stacked layouts on mobile
- Accessible navigation

---

## Security Considerations

1. **Authentication**: All dashboard pages require authentication
2. **Permission Checks**: Specific permissions required for each section
3. **Ownership**: Backend validates data ownership
4. **Token Refresh**: Auto-refresh on 401 errors

---

## Permissions Used

- `bookings.read.own` - View own bookings
- `bookings.cancel` - Cancel bookings
- `payments.read.own` - View own payments
- `payments.refund.request` - Request refunds

---

## Summary

### Key Features:
- ✅ **Dashboard Home**: Summary cards and recent bookings
- ✅ **Bookings List**: Paginated list with filters
- ✅ **Booking Details**: Full booking information with actions
- ✅ **Payments List**: Paginated list with filters
- ✅ **Payment Details**: Full payment information with refund option
- ✅ **Status Badges**: Color-coded status indicators
- ✅ **Filter Tabs**: Easy status filtering
- ✅ **Empty States**: User-friendly empty state messages
- ✅ **Loading States**: Skeleton loaders and spinners
- ✅ **Error Handling**: Comprehensive error states
- ✅ **Mobile-Friendly**: Responsive design
- ✅ **Accessibility**: ARIA labels, keyboard navigation
- ✅ **Permission-Based**: Auth and permission guards
- ✅ **Type Safety**: Full TypeScript + Zod validation

### Benefits:
- **User Experience**: Intuitive dashboard, easy navigation
- **Security**: Authentication and permission checks
- **Performance**: Efficient data fetching, caching
- **Accessibility**: Screen reader friendly, keyboard navigable
- **Maintainability**: Reusable components, consistent patterns

---

## Next Steps

1. **Analytics**: Add charts and graphs for booking trends
2. **Export**: Add export functionality for bookings/payments
3. **Notifications**: Add notification center
4. **Search**: Add search functionality for bookings/payments
5. **Bulk Actions**: Add bulk cancellation/refund options

---

**Ready for Testing**: Dashboard is complete and ready for user testing.


