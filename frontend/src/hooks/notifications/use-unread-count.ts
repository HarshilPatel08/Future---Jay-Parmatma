'use client';

import { useQuery } from '@tanstack/react-query';
import { notificationsApi } from '@/lib/api/notifications-api';

export function useUnreadCount() {
  return useQuery({
    queryKey: ['notifications', 'unread-count'],
    queryFn: async () => {
      const response = await notificationsApi.getUserNotifications({
        isRead: false,
        page: 1,
        pageSize: 1, // We only need the total count
      });
      return response.pagination.totalCount;
    },
    staleTime: 30 * 1000, // 30 seconds
    refetchOnWindowFocus: true,
  });
}


