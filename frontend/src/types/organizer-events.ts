import { z } from 'zod';
import { LocationSchema, EventScheduleSchema, EventCategory, LocationType } from './events';

// Create Event Request Schema
export const CreateEventRequestSchema = z.object({
  title: z.string().min(1, 'Title is required').max(200, 'Title must be less than 200 characters'),
  description: z.string().min(1, 'Description is required').max(5000, 'Description must be less than 5000 characters'),
  category: z.nativeEnum(EventCategory),
  location: LocationSchema,
  schedule: z.object({
    startDateTime: z.string().min(1, 'Start date is required'),
    endDateTime: z.string().min(1, 'End date is required'),
    timezone: z.string().min(1, 'Timezone is required'),
  }),
  maximumAttendees: z.number().int().positive('Maximum attendees must be positive'),
  price: z.number().nonnegative('Price must be non-negative'),
  tags: z.array(z.string()).optional(),
}).refine((data) => {
  const start = new Date(data.schedule.startDateTime);
  const end = new Date(data.schedule.endDateTime);
  return end > start;
}, {
  message: 'End date must be after start date',
  path: ['schedule', 'endDateTime'],
});

export type CreateEventRequest = z.infer<typeof CreateEventRequestSchema>;

// Update Event Request Schema
export const UpdateEventRequestSchema = z.object({
  title: z.string().min(1).max(200).optional(),
  description: z.string().min(1).max(5000).optional(),
  category: z.nativeEnum(EventCategory).optional(),
  location: LocationSchema.optional(),
  schedule: EventScheduleSchema.optional(),
  maximumAttendees: z.number().int().positive().optional(),
  price: z.number().nonnegative().optional(),
  tags: z.array(z.string()).optional(),
});

export type UpdateEventRequest = z.infer<typeof UpdateEventRequestSchema>;

