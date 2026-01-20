# Payment Module - Application Layer Design

## Overview

This document explains the Payment module Application layer design for orchestrating payment flows, integrating with Booking module, and abstracting payment gateways.

---

## Application Layer Design

### Commands

#### CreatePaymentIntentCommand
**Purpose**: Create a payment intent for a booking.

**Input**:
- `UserId` (Guid) - Current user
- `BookingId` (Guid) - Booking to create payment for

**Process**:
1. Check `payments.create` permission
2. Get booking info via `IBookingService`
3. Validate booking exists
4. Validate booking ownership
5. Validate booking status is Reserved
6. Check for existing pending payment (idempotency)
7. Create Payment entity (Pending status)
8. Call `IPaymentGateway.CreatePaymentIntentAsync`
9. Store PaymentIntentId
10. Save payment
11. Raise PaymentCreatedEvent

**Validation**:
- User must have permission
- Booking must exist
- User must own booking
- Booking must be Reserved
- No existing pending payment (or return existing)

**Error Handling**:
- Permission denied → Failure result
- Booking not found → Failure result
- Invalid booking status → Failure result
- Gateway failure → Failure result

**Idempotency**: Returns existing payment intent if one exists for the booking.

---

#### ConfirmPaymentCommand
**Purpose**: Confirm a payment after successful gateway confirmation.

**Input**:
- `UserId` (Guid) - Current user
- `BookingId` (Guid) - Booking ID
- `PaymentIntentId` (string) - Payment intent ID from gateway

**Process**:
1. Check `payments.confirm` permission
2. Get payment by booking ID
3. Validate payment ownership
4. **Idempotency check**: If already Completed, return success
5. Validate payment is Pending
6. Validate PaymentIntentId matches
7. Call `IPaymentGateway.ConfirmPaymentAsync`
8. Confirm payment in domain (Pending → Completed)
9. Save payment
10. Call `IBookingService.ConfirmBookingAsync`
11. Raise PaymentConfirmedEvent

**Validation**:
- User must have permission
- Payment must exist
- User must own payment
- Payment must be Pending (or already Completed for idempotency)
- PaymentIntentId must match

**Idempotency**: Returns success if payment is already confirmed.

**Critical Path**: If booking confirmation fails after payment confirmation, returns error (compensation needed in production).

---

#### CancelPaymentCommand
**Purpose**: Cancel a pending payment.

**Input**:
- `UserId` (Guid) - Current user
- `BookingId` (Guid) - Booking ID
- `Reason` (string?, optional) - Cancellation reason

**Process**:
1. Check `payments.cancel` permission
2. Get payment by booking ID
3. Validate payment ownership
4. Validate payment is Pending
5. Call `IPaymentGateway.CancelPaymentAsync` (if payment intent exists)
6. Cancel payment in domain (Pending → Cancelled)
7. Save payment
8. Call `IBookingService.CancelBookingAsync`
9. Raise PaymentCancelledEvent

**Validation**:
- User must have permission
- Payment must exist
- User must own payment
- Payment must be Pending

---

#### RefundPaymentCommand
**Purpose**: Refund a completed payment.

**Input**:
- `UserId` (Guid) - Current user
- `PaymentId` (Guid) - Payment ID
- `RefundAmount` (decimal?, optional) - Refund amount (null = full refund)
- `Reason` (string?, optional) - Refund reason

**Process**:
1. Check `payments.refund` permission
2. Get payment by ID
3. Validate payment is Completed
4. Validate refund amount doesn't exceed payment amount
5. Call `IPaymentGateway.RefundPaymentAsync`
6. Refund payment in domain (Completed → Refunded)
7. Save payment

**Validation**:
- User must have permission
- Payment must exist
- Payment must be Completed
- Refund amount must be <= payment amount

---

### Queries

#### GetPaymentByIdQuery
**Purpose**: Get a specific payment.

**Input**:
- `PaymentId` (Guid) - Payment ID
- `UserId` (Guid) - Current user

**Output**: `PaymentDto`

**Authorization**: 
- Requires `payments.read.own` permission
- Ownership check enforced

---

#### GetPaymentsByBookingQuery
**Purpose**: Get payments for a booking.

**Input**:
- `BookingId` (Guid) - Booking ID
- `UserId` (Guid) - Current user

**Output**: `List<PaymentDto>`

**Authorization**:
- Requires `payments.read.own` permission
- Booking ownership check enforced

---

#### GetPaymentsByUserQuery
**Purpose**: Get user's payments (paginated).

**Input**:
- `UserId` (Guid) - Current user
- `StatusFilter` (PaymentStatus?, optional) - Filter by status
- `Page` (int, default: 1)
- `PageSize` (int, default: 20, max: 100)

**Output**: `PagedResultDto<PaymentDto>`

**Authorization**:
- Requires `payments.read.own` permission
- Only returns user's own payments

---

## DTOs

### Request DTOs
- `CreatePaymentIntentRequestDto` - BookingId
- `ConfirmPaymentRequestDto` - PaymentIntentId
- `CancelPaymentRequestDto` - Reason (optional)
- `RefundPaymentRequestDto` - RefundAmount (optional), Reason (optional)

### Response DTOs
- `CreatePaymentIntentResponseDto` - Payment, PaymentIntentId, ClientSecret
- `PaymentDto` - Full payment details
- `PagedResultDto<PaymentDto>` - Paginated payment list

### Value Object DTOs
- `MoneyDto` - Amount, Currency

---

## Validators

### CreatePaymentIntentCommandValidator
- Validates UserId is not empty
- Validates BookingId is not empty

### ConfirmPaymentCommandValidator
- Validates UserId is not empty
- Validates BookingId is not empty
- Validates PaymentIntentId is not empty

### CancelPaymentCommandValidator
- Validates UserId is not empty
- Validates BookingId is not empty
- Validates Reason max length (500 chars, if provided)

### RefundPaymentCommandValidator
- Validates UserId is not empty
- Validates PaymentId is not empty
- Validates RefundAmount > 0 (if provided)
- Validates Reason max length (500 chars, if provided)

---

## Integration Points

### IBookingService
**Purpose**: Integrate with Booking module.

**Methods**:
- `GetBookingInfoAsync` - Get booking details (status, amount, etc.)
- `ConfirmBookingAsync` - Confirm booking after payment
- `CancelBookingAsync` - Cancel booking (e.g., payment failure)

**Implementation**: Will be implemented in Application layer to call Booking module commands.

---

### IPaymentGateway
**Purpose**: Abstract payment gateway operations.

**Methods**:
- `CreatePaymentIntentAsync` - Create payment intent
- `ConfirmPaymentAsync` - Confirm payment
- `CancelPaymentAsync` - Cancel payment
- `RefundPaymentAsync` - Refund payment

**Implementation**: Will be implemented in Infrastructure layer (Stripe, PayPal, Razorpay adapters).

---

## Payment Flow

### Standard Flow
1. **Create Booking** → Booking status: Reserved
2. **Create Payment Intent** → Payment status: Pending
3. **User completes payment** → Gateway webhook/confirmation
4. **Confirm Payment** → Payment status: Completed
5. **Confirm Booking** → Booking status: Confirmed

### Failure Flow
1. **Create Payment Intent** → Payment status: Pending
2. **Payment fails** → Gateway webhook/failure
3. **Fail Payment** → Payment status: Failed
4. **Cancel Booking** → Booking status: Cancelled

### Cancellation Flow
1. **Create Payment Intent** → Payment status: Pending
2. **User cancels** → Cancel Payment
3. **Cancel Payment** → Payment status: Cancelled
4. **Cancel Booking** → Booking status: Cancelled

---

## Design Decisions

### 1. Idempotent Confirmation
**Decision**: ConfirmPaymentCommand is idempotent
**Reason**: Prevents duplicate confirmations, handles retries
**Benefit**: Safe to retry on failures

### 2. Booking Confirmation After Payment
**Decision**: Confirm booking only after payment confirmation
**Reason**: Ensures payment is successful before confirming booking
**Benefit**: Prevents unpaid bookings

### 3. Payment Intent Creation
**Decision**: Create payment intent immediately when creating payment
**Reason**: Gateway integration happens upfront
**Benefit**: Better error handling, user sees payment intent immediately

### 4. Ownership Checks in Application Layer
**Decision**: All ownership checks in Application layer
**Reason**: Consistent with Clean Architecture
**Benefit**: Controllers remain thin

### 5. Permission-Based Authorization
**Decision**: Use permissions, not roles
**Reason**: Flexible, scalable authorization
**Benefit**: Easy to add new permissions

---

## Error Handling

### Error Scenarios

1. **Permission Denied** → Failure result
2. **Booking Not Found** → Failure result
3. **Invalid Booking Status** → Failure result
4. **Payment Not Found** → Failure result
5. **Invalid Payment Status** → Failure result
6. **Gateway Failure** → Failure result
7. **Booking Confirmation Failure** → Failure result (critical)

### Error Messages
- Clear, descriptive error messages
- Include current state when relevant
- Actionable error messages

---

## Summary

### Key Features:
- ✅ **Idempotent Operations**: Safe to retry
- ✅ **Permission-Based Authorization**: Flexible access control
- ✅ **Booking Integration**: Seamless booking confirmation
- ✅ **Gateway Abstraction**: Provider-independent
- ✅ **Error Handling**: Comprehensive error scenarios
- ✅ **Pagination**: Efficient data retrieval

### Benefits:
- **Reliability**: Idempotent operations prevent duplicates
- **Security**: Permission-based authorization
- **Maintainability**: Clear separation of concerns
- **Flexibility**: Easy to add new payment providers
- **Testability**: All logic in Application layer

---

**Ready for Infrastructure Layer**: Application layer is complete and ready for Infrastructure layer implementation.


