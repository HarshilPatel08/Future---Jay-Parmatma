import { z } from 'zod';

// Enums
export enum BookingStatus {
  Draft = 0,
  Reserved = 1,
  Confirmed = 2,
  Cancelled = 3,
}

// Money Schema
export const MoneySchema = z.object({
  amount: z.number().nonnegative(),
  currency: z.string().length(3),
});

export type Money = z.infer<typeof MoneySchema>;

// Seat Schema
export const SeatSchema = z.object({
  row: z.string(),
  number: z.string(),
  section: z.string().nullable().optional(),
});

export type Seat = z.infer<typeof SeatSchema>;

// Booking Item Schema (matches backend BookingItemDto)
export const BookingItemSchema = z.object({
  seatNumber: z.string(),
  row: z.string(),
  section: z.string().nullable().optional(),
  price: MoneySchema,
});

export type BookingItem = z.infer<typeof BookingItemSchema>;

// Booking Schema
export const BookingSchema = z.object({
  id: z.string().uuid(),
  userId: z.string().uuid(),
  eventId: z.string().uuid(),
  status: z.nativeEnum(BookingStatus),
  totalAmount: MoneySchema,
  items: z.array(BookingItemSchema),
  createdAt: z.string().datetime(),
  reservedUntil: z.string().datetime().nullable().optional(),
  confirmedAt: z.string().datetime().nullable().optional(),
  cancelledAt: z.string().datetime().nullable().optional(),
  cancellationReason: z.string().nullable().optional(),
});

export type Booking = z.infer<typeof BookingSchema>;

// Create Booking Request Schema
export const CreateBookingRequestSchema = z.object({
  eventId: z.string().uuid(),
  seats: z.array(SeatSchema).min(1, 'At least one seat must be selected'),
});

export type CreateBookingRequest = z.infer<typeof CreateBookingRequestSchema>;

// Create Booking Response Schema
export const CreateBookingResponseSchema = z.object({
  booking: BookingSchema,
  reservedUntil: z.string().datetime(),
});

export type CreateBookingResponse = z.infer<typeof CreateBookingResponseSchema>;

// Cancel Booking Request Schema
export const CancelBookingRequestSchema = z.object({
  reason: z.string().optional(),
});

export type CancelBookingRequest = z.infer<typeof CancelBookingRequestSchema>;

