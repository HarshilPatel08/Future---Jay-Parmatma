# Notifications UI (Inbox, Bell, Toasts) - Frontend Implementation

## Overview

This document describes the frontend implementation for the notifications system, including an inbox page, notification bell in the global nav, and a toast system for real-time feedback.

---

## Pages Implemented

### 1. `/notifications` - Notifications Inbox

**Features**:
- Paginated list of notifications
- Filter tabs: All, Unread, In-App, Email
- Read/unread visual indicator
- Click marks as read (optimistic UI)
- Linked navigation based on RelatedEntityType
- Empty state
- Loading skeletons
- Error handling

**Authentication**:
- Requires authentication (`AuthGuard`)
- Requires `notifications.read.own` permission (`PermissionGuard`)

---

## Components

### NotificationBell Component

**Location**: `src/components/notifications/notification-bell.tsx`

**Features**:
- Global nav integration
- Unread count badge (red circle with count)
- Dropdown preview (latest 5 notifications)
- Link to full inbox
- Click outside to close
- Loading states

**Integration**: Added to `BaseLayout` navigation bar

---

### NotificationDropdown Component

**Location**: `src/components/notifications/notification-dropdown.tsx`

**Features**:
- Shows latest 5 notifications
- Unread count badge in header
- Scrollable list
- "View all notifications" link
- Closes on outside click

---

### NotificationItem Component

**Location**: `src/components/notifications/notification-item.tsx`

**Features**:
- Visual read/unread indicator
- Title and message display
- Time ago formatting
- Type indicator (Email/In-App)
- Click marks as read
- Linked navigation based on RelatedEntityType:
  - Booking → `/dashboard/bookings/{id}`
  - Payment → `/dashboard/payments/{id}`
  - Event → `/events/{id}`

---

### NotificationList Component

**Location**: `src/components/notifications/notification-list.tsx`

**Features**:
- Renders list of notifications
- Loading skeleton states
- Empty state handling
- Click handlers

---

### Toast System

**Components**:
- `Toast` (`src/components/toast/toast.tsx`) - Individual toast component
- `ToastContainer` (`src/components/toast/toast-container.tsx`) - Container for toasts
- `ToastProvider` (`src/components/toast/toast-provider.tsx`) - Provider component

**Features**:
- Success, Error, Info, Warning types
- Auto-dismiss (configurable duration, default 5s)
- Manual dismiss button
- Slide-in animation
- Accessible (ARIA labels, role="alert")
- Global toast helper: `window.toast.success()`, `window.toast.error()`, etc.

**Usage**:
```typescript
// Success toast
window.toast.success('Booking confirmed', 'Your booking has been successfully confirmed.');

// Error toast
window.toast.error('Payment failed', 'Your payment could not be processed.');

// Info toast
window.toast.info('New notification', 'You have a new notification.');

// Warning toast
window.toast.warning('Booking expiring', 'Your booking reservation expires in 5 minutes.');
```

---

## Data Layer

### Zod Validation Schemas

**Location**: `src/types/notifications.ts`

**Schemas**:
- `NotificationSchema` - Full notification details
- `PagedNotificationsResultSchema` - Paginated notifications response

**Enums**:
- `NotificationType` - Email, InApp
- `NotificationStatus` - Pending, Sent, Failed

---

### API Methods

**Location**: `src/lib/api/notifications-api.ts`

**Methods**:
- `getUserNotifications(params?)` - Get paginated notifications with filters
- `markNotificationAsRead(notificationId)` - Mark notification as read

**Features**:
- Zod validation of responses
- Error logging with correlation ID
- Type-safe requests/responses

---

### React Query Hooks

**useUserNotifications** (`src/hooks/notifications/use-user-notifications.ts`):
- Fetches paginated notifications
- Supports type and isRead filtering
- 30-second stale time
- Refetches on window focus

**useMarkNotificationRead** (`src/hooks/notifications/use-mark-notification-read.ts`):
- Marks notification as read
- Optimistic UI updates
- Invalidates notifications cache
- Error logging

**useUnreadCount** (`src/hooks/notifications/use-unread-count.ts`):
- Fetches unread notification count
- Used for bell badge
- 30-second stale time
- Refetches on window focus

---

## Features

### Notification Inbox

**List View**:
- Paginated results (20 per page)
- Status filtering (All, Unread)
- Type filtering (In-App, Email)
- Quick preview of notification details
- Direct links to related entities

**Detail Interaction**:
- Click marks as read (optimistic)
- Visual read/unread indicator
- Time ago formatting
- Type badges

---

### Notification Bell

**Global Nav Integration**:
- Always visible when authenticated
- Unread count badge
- Dropdown preview on click
- Link to full inbox

**Dropdown Preview**:
- Latest 5 notifications
- Unread count in header
- Scrollable list
- Quick access to full inbox

---

### Toast System

**Real-Time Feedback**:
- Success toasts for:
  - Booking confirmed
  - Payment successful
- Error toasts for:
  - Payment failed
  - Booking cancelled
- Auto-dismiss after 5 seconds
- Manual dismiss option
- Accessible notifications

---

## UX Features

### Loading States

- Skeleton loaders for notification lists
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
- Clear call-to-actions
- Helpful guidance

---

### Mobile-Friendly

- Responsive dropdown
- Touch-friendly buttons
- Stacked layouts on mobile
- Accessible navigation

---

### Accessibility

- ARIA labels on interactive elements
- Keyboard navigation
- Screen reader friendly
- Focus indicators
- Role="alert" for toasts

---

## Security Considerations

1. **Authentication**: All notification endpoints require authentication
2. **Permission Checks**: `notifications.read.own` permission required
3. **Ownership**: Backend validates notification ownership
4. **Token Refresh**: Auto-refresh on 401 errors

---

## Integration Points

### Global Layout

**BaseLayout** (`src/components/layouts/base-layout.tsx`):
- NotificationBell added to navigation bar
- Visible when user is authenticated

---

### Root Layout

**Layout** (`src/app/layout.tsx`):
- ToastProvider wraps entire app
- Enables global toast notifications

---

## Summary

### Key Features:
- ✅ **Notifications Inbox**: Paginated list with filters
- ✅ **Notification Bell**: Global nav integration with unread count
- ✅ **Notification Dropdown**: Latest 5 notifications preview
- ✅ **Toast System**: Real-time feedback with auto-dismiss
- ✅ **Read/Unread Indicators**: Visual feedback
- ✅ **Linked Navigation**: Context-aware links to related entities
- ✅ **Optimistic UI**: Instant feedback when marking as read
- ✅ **Loading States**: Skeleton loaders and spinners
- ✅ **Error Handling**: Comprehensive error states
- ✅ **Mobile-Friendly**: Responsive design
- ✅ **Accessibility**: ARIA labels, keyboard navigation
- ✅ **Permission-Based**: Auth and permission guards
- ✅ **Type Safety**: Full TypeScript + Zod validation

### Benefits:
- **User Experience**: Real-time notifications, easy access
- **Security**: Authentication and permission checks
- **Performance**: Efficient data fetching, caching, optimistic updates
- **Accessibility**: Screen reader friendly, keyboard navigable
- **Maintainability**: Reusable components, consistent patterns

---

## Next Steps

1. **Real-Time Updates**: Add WebSocket/SSE for live notifications
2. **Notification Preferences**: Add user preferences for notification types
3. **Bulk Actions**: Add mark all as read, delete notifications
4. **Notification Sounds**: Add optional sound notifications
5. **Desktop Notifications**: Add browser notification API support

---

**Ready for Testing**: Notifications UI is complete and ready for user testing.


