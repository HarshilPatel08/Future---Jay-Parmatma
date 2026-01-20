import { z } from 'zod';

// Enums
export enum EventCategory {
  Music = 1,
  Sports = 2,
  Conference = 3,
  Workshop = 4,
  Festival = 5,
  Theater = 6,
  Comedy = 7,
  Networking = 8,
  Other = 9,
}

export enum LocationType {
  Online = 1,
  Offline = 2,
  Hybrid = 3,
}

export enum EventStatus {
  Draft = 0,
  PendingApproval = 1,
  Approved = 2,
  Published = 3,
  Completed = 4,
  Cancelled = 5,
}

// Location Schema
export const LocationSchema = z.object({
  type: z.nativeEnum(LocationType),
  onlineUrl: z.string().nullable().optional(),
  platformName: z.string().nullable().optional(),
  address: z.string().nullable().optional(),
  city: z.string().nullable().optional(),
  state: z.string().nullable().optional(),
  country: z.string().nullable().optional(),
  postalCode: z.string().nullable().optional(),
  venueName: z.string().nullable().optional(),
});

export type Location = z.infer<typeof LocationSchema>;

// Event Schedule Schema
export const EventScheduleSchema = z.object({
  startDateTime: z.string().datetime(),
  endDateTime: z.string().datetime(),
  timezone: z.string(),
});

export type EventSchedule = z.infer<typeof EventScheduleSchema>;

// Event List Item Schema
export const EventListItemSchema = z.object({
  id: z.string().uuid(),
  title: z.string(),
  category: z.nativeEnum(EventCategory),
  location: LocationSchema,
  schedule: EventScheduleSchema,
  status: z.nativeEnum(EventStatus),
  availableSpots: z.number().int().nonnegative(),
  price: z.number().nonnegative(),
  city: z.string().nullable().optional(),
});

export type EventListItem = z.infer<typeof EventListItemSchema>;

// Event Detail Schema
export const EventSchema = z.object({
  id: z.string().uuid(),
  title: z.string(),
  description: z.string(),
  category: z.nativeEnum(EventCategory),
  tags: z.array(z.string()),
  organizerId: z.string().uuid(),
  location: LocationSchema,
  schedule: EventScheduleSchema,
  status: z.nativeEnum(EventStatus),
  maximumAttendees: z.number().int().positive(),
  currentBookings: z.number().int().nonnegative(),
  availableSpots: z.number().int().nonnegative(),
  price: z.number().nonnegative(),
  publishedAt: z.string().datetime().nullable().optional(),
  createdAt: z.string().datetime(),
  updatedAt: z.string().datetime().nullable().optional(),
});

export type Event = z.infer<typeof EventSchema>;

// Pagination Metadata Schema
export const PaginationMetadataSchema = z.object({
  page: z.number().int().positive(),
  pageSize: z.number().int().positive(),
  totalCount: z.number().int().nonnegative(),
  totalPages: z.number().int().nonnegative(),
  hasPrevious: z.boolean(),
  hasNext: z.boolean(),
});

export type PaginationMetadata = z.infer<typeof PaginationMetadataSchema>;

// Paged Result Schema
export const PagedResultSchema = <T extends z.ZodTypeAny>(itemSchema: T) =>
  z.object({
    data: z.array(itemSchema),
    pagination: PaginationMetadataSchema,
  });

export const PagedEventListResultSchema = PagedResultSchema(EventListItemSchema);
export type PagedEventListResult = z.infer<typeof PagedEventListResultSchema>;

// Event Filters
export interface EventFilters {
  searchTerm?: string;
  city?: string;
  category?: EventCategory;
  startDate?: Date;
  endDate?: Date;
}

// Event Query Params
export interface EventQueryParams {
  page?: number;
  pageSize?: number;
  startDate?: string;
  endDate?: string;
  city?: string;
  category?: string;
  searchTerm?: string;
}
