# Payment Module - Infrastructure Layer Design

## Overview

This document explains the Payment module Infrastructure layer design for EF Core persistence, payment gateway implementations, and Booking module integration.

---

## Infrastructure Components

### 1. PaymentsDbContext

**Schema**: `payments` (schema-per-module)

**DbSet**:
- `Payments` - Payment aggregate root

**Entity Configuration**:

**Payment Entity**:
- Primary key: `Id` (Guid)
- Concurrency token: `RowVersion` (byte[]) with `IsRowVersion()` and `IsConcurrencyToken()`
- Money value object: Owned entity with `Amount` (decimal) and `Currency` (string)
- Status enum: Stored as string column (`PaymentStatus`)
- Provider enum: Stored as string column (`PaymentProvider`)
- PaymentIntentId: String column (max 500 chars) with value object conversion
- Timestamps: CreatedAt, UpdatedAt, CompletedAt, FailedAt, CancelledAt, RefundedAt
- Reasons: FailureReason, CancellationReason (max 1000 chars)
- Indexes:
  - `IX_Payments_BookingId` - On BookingId column
  - `IX_Payments_UserId` - On UserId column
  - `IX_Payments_Status` - On Status column
  - `IX_Payments_BookingId_Status` - Composite on BookingId and Status
  - `IX_Payments_PaymentIntentId` - On PaymentIntentId column (filtered, non-null only)

**Value Object Mapping**:
- Money: Owned entity with Amount and Currency columns
- PaymentIntentId: String column with conversion to/from value object

---

### 2. PaymentRepository

**Implements**: `IPaymentRepository` and `IRepository<Payment>`

**Methods**:
- `GetByIdAsync` - Get payment by ID
- `GetByBookingIdAsync` - Get payment for booking
- `GetByUserIdAsync` - Get user's payments
- `GetByStatusAsync` - Get payments by status
- Standard CRUD methods

**Features**:
- Pure data access (no business logic)
- Efficient queries with proper indexing
- Handles concurrency exceptions gracefully

---

### 3. UnitOfWork

**Implements**: `IUnitOfWork`

**Methods**:
- `SaveChangesAsync` - Save changes to database
- `BeginTransactionAsync` - Start transaction
- `CommitTransactionAsync` - Commit transaction with error handling
- `RollbackTransactionAsync` - Rollback transaction

**Features**:
- Transaction management
- Automatic rollback on errors
- Proper disposal of transactions

---

### 4. StripePaymentGateway

**Implements**: `IPaymentGateway`

**Methods**:
- `CreatePaymentIntentAsync` - Create Stripe payment intent
- `ConfirmPaymentAsync` - Confirm Stripe payment
- `CancelPaymentAsync` - Cancel Stripe payment
- `RefundPaymentAsync` - Refund Stripe payment

**Configuration**:
- SecretKey: From `Stripe:SecretKey` or `STRIPE_SECRET_KEY` environment variable
- WebhookSecret: From `Stripe:WebhookSecret` or `STRIPE_WEBHOOK_SECRET` environment variable

**Features**:
- Uses Stripe.NET SDK
- Idempotent operations (Stripe handles idempotency)
- Safe retry handling
- Comprehensive error logging
- Amount conversion (dollars to cents)

**Error Handling**:
- Stripe exceptions caught and logged
- Returns false on failure (for confirm/cancel)
- Throws InvalidOperationException on refund failure

---

### 5. BookingService

**Implements**: `IBookingService` (from Payments.Application.Interfaces)

**Purpose**: Integrate with Booking module via MediatR

**Methods**:
- `GetBookingInfoAsync` - Get booking info via `GetBookingInfoQuery`
- `ConfirmBookingAsync` - Confirm booking via `ConfirmBookingCommand`
- `CancelBookingAsync` - Cancel booking via `CancelBookingCommand`

**Design**:
- Uses MediatR to call Booking module commands/queries
- No direct database access
- Decouples Payment module from Booking module
- Enables future microservice extraction

**Integration Points**:
- Calls `GetBookingInfoQuery` for booking details
- Calls `ConfirmBookingCommand` after payment confirmation
- Calls `CancelBookingCommand` on payment failure/cancellation

---

## Service Registration

### AddPaymentInfrastructure Extension

**Registers**:
- `PaymentsDbContext` - PostgreSQL with schema `payments`
- `IPaymentRepository` - Payment repository
- `IRepository<Payment>` - Generic repository
- `IUnitOfWork` - Unit of Work
- `IPaymentGateway` - Payment gateway (Stripe by default)
- `IBookingService` - Booking service integration

**Configuration**:
- Connection string: `DefaultConnection`
- Migration history table: `__EFMigrationsHistory` in `payments` schema
- Payment provider: `Payment:Provider` (default: Stripe)

---

## Design Decisions

### 1. Stripe SDK Integration
**Decision**: Use Stripe.NET SDK
**Reason**: Official SDK, well-maintained, comprehensive features
**Benefit**: Reliable payment processing, easy to maintain

### 2. Payment Intent ID Storage
**Decision**: Store as string column with value object conversion
**Reason**: Gateway-specific format, needs to be queryable
**Benefit**: Fast lookups, type safety in domain

### 3. Booking Integration via MediatR
**Decision**: Use MediatR instead of direct repository access
**Reason**: Decouples modules, enables microservice extraction
**Benefit**: Clean separation, testable, scalable

### 4. GetBookingInfoQuery
**Decision**: Created new query without UserId requirement
**Reason**: Payment module needs booking info without user context
**Benefit**: Proper integration, no authorization bypass

### 5. Idempotency Handling
**Decision**: Stripe handles idempotency keys
**Reason**: Gateway-level idempotency is more reliable
**Benefit**: Safe retries, prevents duplicate payments

### 6. Error Handling
**Decision**: Log errors and return false/throw exceptions
**Reason**: Application layer handles business logic
**Benefit**: Clear error propagation, proper logging

---

## Configuration

### appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=EventTicketingPlatform;Username=postgres;Password=postgres"
  },
  "Stripe": {
    "SecretKey": "sk_test_...",
    "WebhookSecret": "whsec_..."
  },
  "Payment": {
    "Provider": "Stripe"
  }
}
```

### Environment Variables

- `STRIPE_SECRET_KEY` - Stripe secret key
- `STRIPE_WEBHOOK_SECRET` - Stripe webhook secret
- `PAYMENT_PROVIDER` - Payment provider (Stripe, PayPal, Razorpay)

---

## Payment Gateway Flow

### Create Payment Intent
1. Application calls `CreatePaymentIntentAsync`
2. StripePaymentGateway creates Stripe PaymentIntent
3. Returns PaymentIntentId
4. Application stores PaymentIntentId in Payment entity

### Confirm Payment
1. Application calls `ConfirmPaymentAsync`
2. StripePaymentGateway confirms Stripe PaymentIntent
3. Returns success/failure
4. Application confirms Payment entity

### Cancel Payment
1. Application calls `CancelPaymentAsync`
2. StripePaymentGateway cancels Stripe PaymentIntent
3. Returns success/failure
4. Application cancels Payment entity

### Refund Payment
1. Application calls `RefundPaymentAsync`
2. StripePaymentGateway creates Stripe Refund
3. Returns RefundId
4. Application refunds Payment entity

---

## Booking Integration Flow

### Get Booking Info
1. Payment module calls `GetBookingInfoAsync`
2. BookingService sends `GetBookingInfoQuery` via MediatR
3. Booking module returns booking info
4. Payment module uses info for payment creation

### Confirm Booking
1. Payment confirmed successfully
2. Payment module calls `ConfirmBookingAsync`
3. BookingService sends `ConfirmBookingCommand` via MediatR
4. Booking module confirms booking
5. Booking status: Reserved → Confirmed

### Cancel Booking
1. Payment cancelled/failed
2. Payment module calls `CancelBookingAsync`
3. BookingService sends `CancelBookingCommand` via MediatR
4. Booking module cancels booking
5. Booking status: Reserved → Cancelled

---

## Concurrency Handling

### Optimistic Concurrency
- `RowVersion` property on Payment entity
- EF Core automatically checks row version on updates
- Throws `DbUpdateConcurrencyException` on conflicts
- Application layer handles retry logic

### Payment Gateway Idempotency
- Stripe supports idempotency keys
- Gateway implementation can be enhanced to use idempotency keys
- Prevents duplicate payment processing

---

## Summary

### Key Features:
- ✅ **EF Core Persistence**: Complete DbContext configuration
- ✅ **Stripe Integration**: Production-ready Stripe gateway
- ✅ **Booking Integration**: MediatR-based module integration
- ✅ **Concurrency Support**: RowVersion for optimistic concurrency
- ✅ **Error Handling**: Comprehensive error handling and logging
- ✅ **Configuration**: Flexible configuration via appsettings/environment variables

### Benefits:
- **Reliability**: Stripe SDK ensures reliable payment processing
- **Decoupling**: MediatR-based integration maintains module independence
- **Scalability**: Ready for microservice extraction
- **Maintainability**: Clear separation of concerns
- **Testability**: All components are testable

---

**Ready for API Layer**: Infrastructure layer is complete and ready for API layer implementation.


