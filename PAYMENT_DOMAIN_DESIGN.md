# Payment Module - Domain Layer Design

## Overview

This document explains the design of the Payment module Domain layer for integrating payment processing with the Booking module.

---

## Domain Model Design

### Payment Aggregate Root

**Purpose**: Represents a payment transaction for a booking.

**Properties**:
- `Id` (Guid) - Unique identifier
- `BookingId` (Guid) - Associated booking
- `UserId` (Guid) - User who made the payment
- `Amount` (Money) - Payment amount with currency
- `Status` (PaymentStatus) - Current state of payment
- `Provider` (PaymentProvider) - Payment gateway provider
- `PaymentIntentId` (PaymentIntentId?) - Gateway payment intent ID
- `FailureReason` (string?) - Reason for failure
- `CancellationReason` (string?) - Reason for cancellation
- `CompletedAt` (DateTime?) - When payment was completed
- `FailedAt` (DateTime?) - When payment failed
- `CancelledAt` (DateTime?) - When payment was cancelled
- `RefundedAt` (DateTime?) - When payment was refunded
- `RowVersion` (byte[]) - Concurrency token

**Lifecycle States**:
1. **Pending** - Payment initiated, awaiting confirmation
2. **Completed** - Payment successfully completed
3. **Failed** - Payment failed
4. **Cancelled** - Payment cancelled
5. **Refunded** - Payment refunded

**State Transitions**:
- Pending → Completed (via `Confirm()`)
- Pending → Failed (via `Fail()`)
- Pending → Cancelled (via `Cancel()`)
- Completed → Refunded (via `Refund()`)

**Business Rules**:
- Payment must be associated with a booking
- Only pending payments can be confirmed, failed, or cancelled
- Only completed payments can be refunded
- PaymentIntentId required when confirming payment
- Failure/Cancellation reasons required

---

### Value Objects

#### Money
**Purpose**: Represent monetary amounts with currency.

**Properties**:
- `Amount` (decimal) - Monetary amount (>= 0)
- `Currency` (string) - ISO 3-letter currency code

**Validation**:
- Amount must be >= 0
- Currency must be valid ISO code (3 characters)

**Operations**:
- `Add()` - Add two Money values (same currency)
- `Multiply()` - Multiply amount by scalar

**Note**: Created in Payments.Domain for module independence, conceptually same as Booking module's Money.

---

#### PaymentIntentId
**Purpose**: Represent payment intent ID from payment gateway.

**Properties**:
- `Value` (string) - Payment intent ID string

**Validation**:
- Cannot be null or empty
- Maximum length: 500 characters

**Usage**: Wraps gateway-specific payment intent IDs (e.g., Stripe payment intent ID).

---

### Enums

#### PaymentStatus
**Values**:
- `Pending` - Payment initiated
- `Completed` - Payment successful
- `Failed` - Payment failed
- `Cancelled` - Payment cancelled
- `Refunded` - Payment refunded

**State Machine**: Clear transitions prevent invalid state changes.

---

#### PaymentProvider
**Values**:
- `Stripe` - Stripe payment gateway
- `PayPal` - PayPal payment gateway
- `Razorpay` - Razorpay payment gateway

**Extensibility**: Easy to add new providers.

---

## Domain Events

### PaymentCreatedEvent
**Raised**: When payment is created
**Properties**: PaymentId, BookingId, UserId, Amount, Currency, Provider

**Purpose**:
- Trigger payment gateway integration
- Send confirmation email
- Analytics tracking

---

### PaymentConfirmedEvent
**Raised**: When payment is confirmed/completed
**Properties**: PaymentId, BookingId, UserId, PaymentIntentId, ConfirmedAt

**Purpose**:
- Confirm booking
- Send confirmation email
- Update booking status
- Analytics tracking

---

### PaymentFailedEvent
**Raised**: When payment fails
**Properties**: PaymentId, BookingId, UserId, FailureReason

**Purpose**:
- Cancel booking
- Send failure notification
- Analytics tracking
- Retry logic (future)

---

### PaymentCancelledEvent
**Raised**: When payment is cancelled
**Properties**: PaymentId, BookingId, UserId, CancellationReason

**Purpose**:
- Cancel booking
- Send cancellation notification
- Analytics tracking
- Refund processing (if needed)

---

## Domain Interfaces

### IPaymentRepository
**Purpose**: Repository interface for Payment aggregate.

**Methods**:
- `GetByIdAsync(Guid id)` - Get payment by ID
- `GetByBookingIdAsync(Guid bookingId)` - Get payment for booking
- `GetByUserIdAsync(Guid userId)` - Get user's payments
- `GetByStatusAsync(PaymentStatus status)` - Get payments by status
- Standard CRUD methods from `IRepository<Payment>`

**Note**: Implementation in Infrastructure layer.

---

### IPaymentGateway
**Purpose**: Payment gateway abstraction for external providers.

**Methods**:
- `CreatePaymentIntentAsync()` - Create payment intent
- `ConfirmPaymentAsync()` - Confirm payment
- `CancelPaymentAsync()` - Cancel payment
- `RefundPaymentAsync()` - Refund payment

**Note**: Implementation in Infrastructure layer (Stripe, PayPal, Razorpay adapters).

**Design**: Gateway-agnostic interface allows switching providers without changing domain logic.

---

### IBookingService
**Purpose**: Integration interface for Booking module.

**Methods**:
- `ConfirmBookingAsync()` - Confirm booking after payment
- `CancelBookingAsync()` - Cancel booking (e.g., payment failure)

**Note**: Implementation in Application layer (calls Booking module commands).

**Design**: Decouples Payment domain from Booking domain, enables future microservice extraction.

---

## Design Decisions

### 1. Money Value Object in Payments.Domain
**Decision**: Created Money in Payments.Domain (not shared)
**Reason**: Module independence, no cross-module domain dependencies
**Trade-off**: Slight duplication, but maintains modular monolith principles

### 2. PaymentIntentId as Value Object
**Decision**: Wrapped string in value object
**Reason**: Type safety, validation, encapsulation
**Benefit**: Prevents invalid payment intent IDs

### 3. State Machine in Domain Methods
**Decision**: State transitions enforced in domain methods
**Reason**: Prevents invalid state changes, encapsulates business rules
**Benefit**: Type-safe state machine, testable

### 4. Domain Events for Integration
**Decision**: Events raised for all state changes
**Reason**: Decoupled integration, notifications, analytics
**Benefit**: Future microservice readiness

### 5. IBookingService Interface
**Decision**: Interface for Booking integration
**Reason**: Decouples Payment from Booking domain
**Benefit**: Can be implemented via events or direct calls

### 6. RowVersion for Concurrency
**Decision**: Added RowVersion property
**Reason**: Optimistic concurrency for payment updates
**Benefit**: Prevents race conditions in payment processing

---

## State Transition Rules

### Confirm Payment
- **From**: Pending
- **To**: Completed
- **Required**: PaymentIntentId
- **Side Effects**: Sets CompletedAt, clears failure/cancellation reasons

### Fail Payment
- **From**: Pending
- **To**: Failed
- **Required**: FailureReason
- **Side Effects**: Sets FailedAt

### Cancel Payment
- **From**: Pending
- **To**: Cancelled
- **Required**: CancellationReason
- **Side Effects**: Sets CancelledAt

### Refund Payment
- **From**: Completed
- **To**: Refunded
- **Optional**: Refund amount (null = full refund)
- **Side Effects**: Sets RefundedAt

---

## Summary

### Key Features:
- ✅ **Payment Aggregate Root**: Encapsulates payment lifecycle
- ✅ **State Machine**: Enforced transitions prevent invalid states
- ✅ **Domain Events**: Decoupled integration points
- ✅ **Value Objects**: Money, PaymentIntentId for type safety
- ✅ **Gateway Abstraction**: IPaymentGateway for provider independence
- ✅ **Booking Integration**: IBookingService for module decoupling
- ✅ **Concurrency Support**: RowVersion for optimistic concurrency
- ✅ **Clean Architecture**: Zero external dependencies (except SharedKernel)

### Benefits:
- **Testability**: Domain logic can be unit tested without infrastructure
- **Flexibility**: Easy to switch payment providers
- **Maintainability**: Clear separation of concerns
- **Scalability**: Ready for microservice extraction
- **Type Safety**: Value objects prevent invalid data

---

**Ready for Application Layer**: Domain layer is complete and ready for Application layer implementation.


