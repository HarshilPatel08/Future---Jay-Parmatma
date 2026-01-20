import { apiClient } from './client';
import {
  Notification,
  NotificationType,
  PagedNotificationsResult,
  PagedNotificationsResultSchema,
  NotificationSchema,
} from '@/types/notifications';
import { logger } from '../logging/logger';

export const notificationsApi = {
  /**
   * Get user's notifications (paginated)
   */
  async getUserNotifications(params?: {
    type?: NotificationType;
    isRead?: boolean;
    page?: number;
    pageSize?: number;
  }): Promise<PagedNotificationsResult> {
    try {
      const queryParams = new URLSearchParams();
      if (params?.type !== undefined) queryParams.append('type', NotificationType[params.type]);
      if (params?.isRead !== undefined) queryParams.append('isRead', params.isRead.toString());
      if (params?.page) queryParams.append('page', params.page.toString());
      if (params?.pageSize) queryParams.append('pageSize', params.pageSize.toString());

      logger.debug('Fetching user notifications', { params });
      const response = await apiClient.get<PagedNotificationsResult>(`/api/notifications/my?${queryParams.toString()}`);
      
      // Validate response with Zod
      const validated = PagedNotificationsResultSchema.parse(response);
      return validated;
    } catch (error) {
      logger.error('Error fetching user notifications', error as Error);
      throw error;
    }
  },

  /**
   * Mark notification as read
   */
  async markNotificationAsRead(notificationId: string): Promise<Notification> {
    try {
      logger.debug('Marking notification as read', { notificationId });
      const response = await apiClient.post<Notification>(`/api/notifications/${notificationId}/read`, {});
      
      // Validate response with Zod
      const validated = NotificationSchema.parse(response);
      return validated;
    } catch (error) {
      logger.error('Error marking notification as read', error as Error, { notificationId });
      throw error;
    }
  },
};


