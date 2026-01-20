'use client';

import { useQuery } from '@tanstack/react-query';
import { adminEventsApi } from '@/lib/api/admin-events-api';

interface UsePendingEventsParams {
  page?: number;
  pageSize?: number;
}

export function usePendingEvents(params: UsePendingEventsParams = {}) {
  const { page = 1, pageSize = 20 } = params;

  return useQuery({
    queryKey: ['admin', 'events', 'pending', { page, pageSize }],
    queryFn: () => adminEventsApi.getPendingEvents({
      page,
      pageSize,
    }),
    staleTime: 30 * 1000, // 30 seconds
  });
}


