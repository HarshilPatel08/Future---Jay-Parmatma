import { z } from 'zod';
import { MoneySchema } from './bookings';

// Enums
export enum PaymentStatus {
  Pending = 0,
  Completed = 1,
  Failed = 2,
  Cancelled = 3,
  Refunded = 4,
}

export enum PaymentProvider {
  Stripe = 0,
  PayPal = 1,
  Razorpay = 2,
}

// Payment Schema
export const PaymentSchema = z.object({
  id: z.string().uuid(),
  bookingId: z.string().uuid(),
  userId: z.string().uuid(),
  amount: MoneySchema,
  status: z.nativeEnum(PaymentStatus),
  provider: z.nativeEnum(PaymentProvider),
  paymentIntentId: z.string().nullable().optional(),
  failureReason: z.string().nullable().optional(),
  cancellationReason: z.string().nullable().optional(),
  createdAt: z.string().datetime(),
  completedAt: z.string().datetime().nullable().optional(),
  failedAt: z.string().datetime().nullable().optional(),
  cancelledAt: z.string().datetime().nullable().optional(),
  refundedAt: z.string().datetime().nullable().optional(),
});

export type Payment = z.infer<typeof PaymentSchema>;

// Create Payment Intent Request Schema
export const CreatePaymentIntentRequestSchema = z.object({
  bookingId: z.string().uuid(),
});

export type CreatePaymentIntentRequest = z.infer<typeof CreatePaymentIntentRequestSchema>;

// Create Payment Intent Response Schema
export const CreatePaymentIntentResponseSchema = z.object({
  payment: PaymentSchema,
  paymentIntentId: z.string(),
  clientSecret: z.string(),
});

export type CreatePaymentIntentResponse = z.infer<typeof CreatePaymentIntentResponseSchema>;

// Confirm Payment Request Schema
export const ConfirmPaymentRequestSchema = z.object({
  bookingId: z.string().uuid(),
  paymentIntentId: z.string(),
});

export type ConfirmPaymentRequest = z.infer<typeof ConfirmPaymentRequestSchema>;

// Cancel Payment Request Schema
export const CancelPaymentRequestSchema = z.object({
  reason: z.string().optional(),
});

export type CancelPaymentRequest = z.infer<typeof CancelPaymentRequestSchema>;

