# Payments Module - Database Migration Guide

## Creating Initial Migration

To create the initial migration for the Payments module, run:

```bash
cd src/Modules/Payments/Payments.Infrastructure
dotnet ef migrations add InitialPaymentsSchema --startup-project ../../Payments.API/Payments.API.csproj --context PaymentsDbContext
```

## Migration Details

The initial migration will create:

### Table: `payments.Payments`

**Columns:**
- `Id` (uuid, PK)
- `BookingId` (uuid, required)
- `UserId` (uuid, required)
- `Amount` (decimal(18,2), required) - Money value object amount
- `Currency` (varchar(3), required) - Money value object currency
- `Status` (varchar(50), required) - Enum as string
- `Provider` (varchar(50), required) - Enum as string
- `PaymentIntentId` (varchar(500), nullable) - Payment intent ID from gateway
- `FailureReason` (varchar(1000), nullable)
- `CancellationReason` (varchar(1000), nullable)
- `RowVersion` (bytea) - Concurrency token
- `CreatedAt` (timestamp, required)
- `UpdatedAt` (timestamp, nullable)
- `CompletedAt` (timestamp, nullable)
- `FailedAt` (timestamp, nullable)
- `CancelledAt` (timestamp, nullable)
- `RefundedAt` (timestamp, nullable)

**Indexes:**
1. `IX_Payments_BookingId` - On `BookingId` column
2. `IX_Payments_UserId` - On `UserId` column
3. `IX_Payments_Status` - On `Status` column
4. `IX_Payments_BookingId_Status` - Composite on `BookingId` and `Status`
5. `IX_Payments_PaymentIntentId` - On `PaymentIntentId` column (filtered, non-null only)

## Applying Migration

```bash
dotnet ef database update --startup-project ../../Payments.API/Payments.API.csproj --context PaymentsDbContext
```

## Notes

- **Schema**: All tables are in `payments` schema
- **Concurrency**: RowVersion is automatically managed by EF Core
- **Value Objects**: Money is stored as owned entity with Amount and Currency columns
- **Cross-Module**: BookingId has no FK constraint (cross-module reference)
- **Payment Intent ID**: Indexed for fast gateway lookups

## Stripe Configuration

Configure Stripe in `appsettings.json`:

```json
{
  "Stripe": {
    "SecretKey": "sk_test_...",
    "WebhookSecret": "whsec_..."
  },
  "Payment": {
    "Provider": "Stripe"
  }
}
```

Or use environment variables:
- `STRIPE_SECRET_KEY`
- `STRIPE_WEBHOOK_SECRET`
- `PAYMENT_PROVIDER`

## Testing Payment Gateway

After migration, test payment gateway:

1. Create payment intent: `CreatePaymentIntentAsync(amount, metadata)`
2. Confirm payment: `ConfirmPaymentAsync(paymentIntentId)`
3. Cancel payment: `CancelPaymentAsync(paymentIntentId)`
4. Refund payment: `RefundPaymentAsync(paymentIntentId, amount)`

## Idempotency

Stripe supports idempotency keys. The gateway implementation can be enhanced to use idempotency keys for safe retries.


