import { z } from 'zod';

// Enums
export enum NotificationType {
  Email = 0,
  InApp = 1,
}

export enum NotificationStatus {
  Pending = 0,
  Sent = 1,
  Failed = 2,
}

// Notification Schema
export const NotificationSchema = z.object({
  id: z.string().uuid(),
  userId: z.string().uuid(),
  type: z.nativeEnum(NotificationType),
  status: z.nativeEnum(NotificationStatus),
  title: z.string(),
  message: z.string(),
  emailAddress: z.string().nullable().optional(),
  relatedEntityType: z.string().nullable().optional(),
  relatedEntityId: z.string().uuid().nullable().optional(),
  createdAt: z.string().datetime(),
  sentAt: z.string().datetime().nullable().optional(),
  readAt: z.string().datetime().nullable().optional(),
  isRead: z.boolean(),
  failureReason: z.string().nullable().optional(),
  retryCount: z.number().int(),
});

export type Notification = z.infer<typeof NotificationSchema>;

// Paginated Notifications Schema
export const PagedNotificationsResultSchema = z.object({
  data: z.array(NotificationSchema),
  pagination: z.object({
    page: z.number().int(),
    pageSize: z.number().int(),
    totalCount: z.number().int(),
    totalPages: z.number().int(),
    hasPrevious: z.boolean(),
    hasNext: z.boolean(),
  }),
});

export type PagedNotificationsResult = z.infer<typeof PagedNotificationsResultSchema>;


