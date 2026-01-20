'use client';

import { useQuery } from '@tanstack/react-query';
import { notificationsApi } from '@/lib/api/notifications-api';
import { NotificationType } from '@/types/notifications';

interface UseUserNotificationsParams {
  type?: NotificationType;
  isRead?: boolean;
  page?: number;
  pageSize?: number;
}

export function useUserNotifications(params: UseUserNotificationsParams = {}) {
  const { type, isRead, page = 1, pageSize = 20 } = params;

  return useQuery({
    queryKey: ['notifications', 'user', { type, isRead, page, pageSize }],
    queryFn: () => notificationsApi.getUserNotifications({
      type,
      isRead,
      page,
      pageSize,
    }),
    staleTime: 30 * 1000, // 30 seconds
    refetchOnWindowFocus: true, // Refetch when window gains focus
  });
}


