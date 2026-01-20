# Payment Flow UI (Stripe Integration) - Frontend Implementation

## Overview

This document describes the frontend implementation for the payment flow, allowing users to pay for reserved bookings using Stripe Elements.

---

## Pages Implemented

### 1. `/bookings/[id]/pay` - Payment Page

**Features**:
- Load booking details
- Validate booking status (must be Reserved)
- Create or reuse Stripe PaymentIntent
- Display Stripe Elements payment form
- Confirm payment on success
- Handle payment errors
- Allow cancellation
- Price breakdown sidebar
- Mobile-friendly responsive layout

**Authentication**:
- Requires authentication (`AuthGuard`)
- Requires `payments.create` permission (`PermissionGuard`)

**Components**:
- `StripePaymentForm` - Stripe Elements payment form
- `PaymentSummary` - Order summary sidebar

---

### 2. `/payments/success` - Payment Success Page

**Features**:
- Display success message
- Show payment and booking details
- Links to booking details and bookings list
- Confirmation timestamp

**Authentication**:
- Requires authentication (`AuthGuard`)

---

### 3. `/payments/cancel` - Payment Cancel Page

**Features**:
- Display cancellation message
- Explain what happened
- Links to retry booking or browse events
- Booking ID display

**Authentication**:
- Requires authentication (`AuthGuard`)

---

## Data Layer

### Zod Validation Schemas

**Location**: `src/types/payments.ts`

**Schemas**:
- `PaymentSchema` - Full payment details
- `CreatePaymentIntentRequestSchema` - Request validation
- `CreatePaymentIntentResponseSchema` - Response validation
- `ConfirmPaymentRequestSchema` - Confirmation request
- `CancelPaymentRequestSchema` - Cancellation request

**Enums**:
- `PaymentStatus` - Pending, Completed, Failed, Cancelled, Refunded
- `PaymentProvider` - Stripe, PayPal, Razorpay

---

### API Methods

**Location**: `src/lib/api/payments-api.ts`

**Methods**:
- `createPaymentIntent(request)` - Create payment intent
- `confirmPayment(request)` - Confirm payment
- `cancelPayment(bookingId, reason?)` - Cancel payment
- `getPayment(paymentId)` - Get payment details

**Features**:
- Zod validation of responses
- Error logging with correlation ID
- Type-safe requests/responses

---

### React Query Hooks

**useCreatePaymentIntent** (`src/hooks/payments/use-create-payment-intent.ts`):
- Creates payment intent via API
- Returns client secret and payment intent ID
- Error logging

**useConfirmPayment** (`src/hooks/payments/use-confirm-payment.ts`):
- Confirms payment via API
- Invalidates bookings and payments cache
- Redirects to success page
- Error logging

**useCancelPayment** (`src/hooks/payments/use-cancel-payment.ts`):
- Cancels payment via API
- Invalidates bookings and payments cache
- Redirects to cancel page
- Error logging

---

## UI Components

### StripePaymentForm Component

**Location**: `src/components/payments/stripe-payment-form.tsx`

**Features**:
- Stripe Elements integration
- Payment form with tabs layout
- Real-time validation
- Error handling
- Loading states
- Cancel button
- Accessible form

**Props**:
- `clientSecret` - Stripe client secret
- `onSuccess` - Success callback
- `onError` - Error callback
- `onCancel` - Cancel callback

**Stripe Elements**:
- Uses `PaymentElement` for card input
- Handles 3D Secure authentication
- Redirects only if required

---

### PaymentSummary Component

**Location**: `src/components/payments/payment-summary.tsx`

**Features**:
- Displays booking items
- Shows seat labels
- Calculates total amount
- Currency formatting
- Sticky positioning on desktop

**Props**:
- `booking` - Booking object

---

## Payment Flow

### Payment Initiation Flow

1. User clicks "Proceed to Payment" on booking confirmation page
2. Navigates to `/bookings/[id]/pay`
3. `AuthGuard` checks authentication
4. `PermissionGuard` checks `payments.create` permission
5. Page loads booking details
6. Validates booking status (must be Reserved)
7. Creates payment intent via API
8. Receives client secret and payment intent ID
9. Initializes Stripe Elements with client secret
10. Displays payment form

---

### Payment Processing Flow

1. User enters payment details in Stripe Elements form
2. User clicks "Pay Now"
3. Form validates payment details
4. Stripe processes payment
5. If 3D Secure required: Redirects to authentication
6. On success: Calls `onSuccess` callback
7. `useConfirmPayment` mutation called
8. Backend confirms payment
9. Booking status updated to Confirmed
10. Redirects to `/payments/success`

---

### Payment Error Flow

1. Payment fails (card declined, insufficient funds, etc.)
2. Stripe returns error
3. Error message displayed in form
4. User can retry payment
5. Or cancel payment (cancels booking)

---

### Payment Cancellation Flow

1. User clicks "Cancel" button
2. Confirmation dialog shown
3. If confirmed: `useCancelPayment` mutation called
4. Backend cancels payment and booking
5. Redirects to `/payments/cancel`

---

## Error Handling

### Payment Errors

**Stripe Errors**:
- Card declined
- Insufficient funds
- Invalid card details
- Network errors

**Handling**:
- Display user-friendly error messages
- Allow retry
- Log errors with correlation ID

---

### API Errors

**400 Bad Request**:
- Invalid booking status
- Payment intent already confirmed
- Validation errors

**404 Not Found**:
- Booking not found
- Payment not found

**409 Conflict**:
- Booking already confirmed
- Payment intent conflict

**Handling**:
- Display error banners
- Redirect to appropriate page
- Log errors with correlation ID

---

## UX Features

### Loading States

- Skeleton loaders during data fetch
- Payment form loading spinner
- Button loading states
- Disabled states during processing

---

### Error Banners

- Red banner for errors
- Yellow banner for warnings
- Green banner for success
- Accessible error messages

---

### Mobile-Friendly

- Responsive grid layout
- Touch-friendly buttons
- Stacked layout on mobile
- Sticky summary on desktop

---

### Accessibility

- ARIA labels on form elements
- Keyboard navigation
- Screen reader friendly
- Focus indicators

---

## Security Considerations

1. **No Secret Keys**: Only publishable key on frontend
2. **Client Secret**: Received from backend, never exposed
3. **Authentication**: All payment endpoints require authentication
4. **Permission Checks**: `payments.create` permission required
5. **Ownership**: Backend validates payment ownership
6. **HTTPS Only**: Stripe requires HTTPS in production
7. **Token Refresh**: Auto-refresh on 401 errors

---

## Stripe Integration

### Stripe Elements

**Setup**:
- Load Stripe.js with publishable key
- Initialize `Elements` provider with client secret
- Use `PaymentElement` for card input
- Handle payment confirmation

**Features**:
- Real-time validation
- 3D Secure support
- Multiple payment methods
- Mobile-optimized UI

---

### Payment Confirmation

**Flow**:
1. Stripe processes payment
2. Returns payment intent status
3. Frontend calls backend to confirm
4. Backend validates and updates booking
5. Redirects to success page

---

## Configuration

### Stripe Publishable Key

**Environment Variable**: `NEXT_PUBLIC_STRIPE_PUBLISHABLE_KEY`

**Location**: `.env.local` (frontend)

**Note**: Never commit secret keys to version control

---

## Dependencies Added

- `@stripe/react-stripe-js` - Stripe Elements React components

---

## Summary

### Key Features:
- ✅ **Payment Page**: Stripe Elements integration with payment form
- ✅ **Success Page**: Payment confirmation with booking details
- ✅ **Cancel Page**: Payment cancellation handling
- ✅ **Stripe Integration**: Full Stripe Elements support
- ✅ **Error Handling**: Comprehensive error states
- ✅ **Loading States**: Skeleton loaders and spinners
- ✅ **Mobile-Friendly**: Responsive design
- ✅ **Accessibility**: ARIA labels, keyboard navigation
- ✅ **Permission-Based**: Auth and permission guards
- ✅ **Type Safety**: Full TypeScript + Zod validation

### Benefits:
- **User Experience**: Smooth payment flow, clear feedback
- **Security**: No secret keys, secure payment processing
- **Reliability**: Error handling, retry mechanisms
- **Performance**: Optimistic updates, efficient re-renders
- **Accessibility**: Screen reader friendly, keyboard navigable

---

## Next Steps

1. **Webhook Integration**: Handle Stripe webhooks for payment status updates
2. **Payment History**: Add "My Payments" page
3. **Refund Flow**: Implement refund UI
4. **Email Notifications**: Trigger on payment success/failure
5. **Analytics**: Track payment conversion rates

---

**Ready for Testing**: Payment flow is complete and ready for user testing.


