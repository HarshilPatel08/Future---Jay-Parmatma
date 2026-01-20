# Booking Flow (Seat Selection & Reservation) - Frontend Implementation

## Overview

This document describes the frontend implementation for the booking flow, allowing users to select seats and reserve them with a 15-minute reservation window.

---

## Pages Implemented

### 1. `/events/[id]/book` - Seat Selection Page

**Features**:
- Visual seat grid with row/number layout
- Seat states: available, selected, locked, unavailable
- Max seats per booking (configurable, default: 10)
- Real-time seat selection
- Booking summary sidebar
- Conflict handling (409 errors)
- Mobile-friendly responsive layout

**Authentication**:
- Requires authentication (`AuthGuard`)
- Requires `bookings.create` permission (`PermissionGuard`)

**Components**:
- `SeatGrid` - Interactive seat selection grid
- `Seat` - Individual seat component
- `BookingSummary` - Sidebar summary with pricing

---

### 2. `/bookings/[id]/confirm` - Booking Confirmation Page

**Features**:
- Display booking details
- Reservation countdown timer (15 minutes)
- Auto-expiry handling
- Manual cancellation
- Proceed to payment button
- Status badges (Reserved, Confirmed, Cancelled)
- Seat list with pricing

**Authentication**:
- Requires authentication (`AuthGuard`)

**Components**:
- `ReservationCountdown` - Countdown timer component
- Booking details display
- Action buttons (Payment, Cancel)

---

## Data Layer

### Zod Validation Schemas

**Location**: `src/types/bookings.ts`

**Schemas**:
- `MoneySchema` - Amount and currency
- `SeatSchema` - Row, number, optional section
- `BookingItemSchema` - Seat details with price
- `BookingSchema` - Full booking details
- `CreateBookingRequestSchema` - Request validation
- `CreateBookingResponseSchema` - Response validation

**Enums**:
- `BookingStatus` - Draft, Reserved, Confirmed, Cancelled

---

### API Methods

**Location**: `src/lib/api/bookings-api.ts`

**Methods**:
- `createBooking(request)` - Create new booking
- `getBooking(bookingId)` - Get booking details
- `cancelBooking(bookingId, reason?)` - Cancel booking

**Features**:
- Zod validation of responses
- Error logging with correlation ID
- Type-safe requests/responses

---

### React Query Hooks

**useCreateBooking** (`src/hooks/bookings/use-create-booking.ts`):
- Creates booking via API
- Invalidates bookings cache
- Redirects to confirmation page on success
- Error logging

**useBooking** (`src/hooks/bookings/use-booking.ts`):
- Fetches booking details
- Auto-refetches every 10 seconds if Reserved status
- 30-second stale time

**useCancelBooking** (`src/hooks/bookings/use-cancel-booking.ts`):
- Cancels booking via API
- Invalidates bookings cache
- Redirects to bookings list
- Error logging

---

## UI Components

### Seat Component

**Location**: `src/components/bookings/seat.tsx`

**Features**:
- Visual seat representation
- States: available, selected, locked, unavailable
- Color-coded states
- Price display on selected seats
- Accessible (ARIA labels)
- Click handler
- Disabled state

**Props**:
- `seat` - Seat object (row, number, section)
- `state` - Seat state
- `price` - Optional price
- `onClick` - Click handler
- `disabled` - Disabled flag

---

### SeatGrid Component

**Location**: `src/components/bookings/seat-grid.tsx`

**Features**:
- Generates seat layout (mock - in production from API)
- Groups seats by section and row
- Visual legend
- Max seats warning
- Handles seat selection/deselection
- Displays locked seats
- Responsive grid layout

**Props**:
- `eventId` - Event ID
- `selectedSeats` - Array of selected seats
- `onSeatToggle` - Toggle handler
- `maxSeats` - Maximum seats per booking
- `lockedSeats` - Array of locked seats

**Note**: Currently uses mock seat layout. In production, seat layout should come from the API.

---

### BookingSummary Component

**Location**: `src/components/bookings/booking-summary.tsx`

**Features**:
- Displays selected seats
- Shows event title and date
- Calculates total amount
- Seat labels with section/row/number
- Currency formatting
- Sticky positioning on desktop

**Props**:
- `selectedSeats` - Array of selected seats
- `seatPrice` - Price per seat
- `currency` - Currency code
- `eventTitle` - Optional event title
- `eventDate` - Optional event date

---

### ReservationCountdown Component

**Location**: `src/components/bookings/reservation-countdown.tsx`

**Features**:
- Real-time countdown timer
- Updates every second
- Expired state handling
- Visual warning (yellow banner)
- Expired message (red banner)
- Calls `onExpired` callback when expired

**Props**:
- `reservedUntil` - Expiry date/time
- `onExpired` - Callback when expired

---

## Booking Flow

### Seat Selection Flow

1. User navigates to `/events/[id]/book`
2. `AuthGuard` checks authentication
3. `PermissionGuard` checks `bookings.create` permission
4. Page loads event details
5. Seat grid displays available seats
6. User selects seats (up to max limit)
7. Booking summary updates in real-time
8. User clicks "Reserve seats"
9. `useCreateBooking` mutation called
10. API creates booking and locks seats
11. On success: Redirect to `/bookings/{id}/confirm`
12. On conflict (409): Show error, allow retry

---

### Confirmation Flow

1. User lands on `/bookings/{id}/confirm`
2. `useBooking` hook fetches booking details
3. If Reserved: Countdown timer starts
4. User can:
   - Proceed to payment
   - Cancel booking
5. If expired: Redirect back to seat selection
6. If Confirmed: Show success message
7. If Cancelled: Show cancellation message

---

## Error Handling

### Conflict Errors (409)

**Scenario**: Seat already locked by another user

**Handling**:
- Display user-friendly error message
- Show "Refresh seat availability" button
- Allow user to select different seats
- Log error with correlation ID

---

### Network Errors

**Handling**:
- React Query retry logic
- User-friendly error messages
- Loading states during retries

---

### Validation Errors

**Handling**:
- Zod schema validation
- Type-safe error messages
- Inline form validation

---

## UX Features

### Loading States

- Skeleton loaders during data fetch
- Button loading spinners
- Disabled states during mutations

---

### Error Banners

- Red banner for errors
- Yellow banner for warnings
- Green banner for success
- Accessible error messages

---

### Mobile-Friendly

- Responsive grid layout
- Touch-friendly seat buttons
- Stacked layout on mobile
- Sticky summary on desktop

---

### Accessibility

- ARIA labels on seats
- Keyboard navigation
- Screen reader friendly
- Focus indicators

---

## Security Considerations

1. **Authentication**: All booking endpoints require authentication
2. **Permission Checks**: `bookings.create` permission required
3. **Ownership**: Backend validates booking ownership
4. **Seat Locking**: Backend handles seat locking (Redis)
5. **Conflict Resolution**: 409 errors handled gracefully
6. **Token Refresh**: Auto-refresh on 401 errors

---

## Configuration

### Max Seats Per Booking

**Location**: `src/app/(user)/events/[id]/book/page.tsx`

**Default**: 10 seats

**Configurable**: Change `MAX_SEATS_PER_BOOKING` constant

---

### Reservation Duration

**Backend**: 15 minutes (configured in backend)

**Frontend**: Displays countdown from `reservedUntil` timestamp

---

## Dependencies Added

- `clsx` - Conditional class names
- `tailwind-merge` - Tailwind class merging

---

## Summary

### Key Features:
- ✅ **Seat Selection**: Visual grid with interactive seats
- ✅ **Booking Creation**: API integration with conflict handling
- ✅ **Reservation Countdown**: Real-time timer with expiry handling
- ✅ **Booking Confirmation**: Detailed confirmation page
- ✅ **Error Handling**: Comprehensive error states
- ✅ **Loading States**: Skeleton loaders and spinners
- ✅ **Mobile-Friendly**: Responsive design
- ✅ **Accessibility**: ARIA labels, keyboard navigation
- ✅ **Permission-Based**: Auth and permission guards
- ✅ **Type Safety**: Full TypeScript + Zod validation

### Benefits:
- **User Experience**: Intuitive seat selection, clear feedback
- **Reliability**: Conflict handling, error recovery
- **Security**: Authentication and permission checks
- **Performance**: Optimistic updates, efficient re-renders
- **Accessibility**: Screen reader friendly, keyboard navigable

---

## Next Steps

1. **Seat Layout API**: Replace mock seat layout with API endpoint
2. **Locked Seats API**: Fetch real-time locked seats from API
3. **Payment Integration**: Connect "Proceed to Payment" button
4. **Booking History**: Add "My Bookings" page
5. **Email Notifications**: Trigger on booking creation/confirmation
6. **Analytics**: Track booking conversion rates

---

**Ready for Testing**: Booking flow is complete and ready for user testing.


