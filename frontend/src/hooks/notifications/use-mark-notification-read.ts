'use client';

import { useMutation, useQueryClient } from '@tanstack/react-query';
import { notificationsApi } from '@/lib/api/notifications-api';
import { logger } from '@/lib/logging/logger';

export function useMarkNotificationRead() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async (notificationId: string) => {
      logger.debug('Marking notification as read', { notificationId });
      return notificationsApi.markNotificationAsRead(notificationId);
    },
    onSuccess: (data) => {
      logger.info('Notification marked as read', { notificationId: data.id });
      
      // Invalidate notifications queries to refresh the list
      queryClient.invalidateQueries({ queryKey: ['notifications'] });
      
      // Optimistically update the notification in cache
      queryClient.setQueryData(['notifications', 'user'], (old: any) => {
        if (!old) return old;
        return {
          ...old,
          data: old.data.map((n: any) =>
            n.id === data.id ? { ...n, isRead: true, readAt: data.readAt } : n
          ),
        };
      });
    },
    onError: (error: Error) => {
      logger.error('Failed to mark notification as read', error);
    },
  });
}


