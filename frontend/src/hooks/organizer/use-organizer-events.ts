'use client';

import { useQuery } from '@tanstack/react-query';
import { organizerEventsApi } from '@/lib/api/organizer-events-api';
import { EventStatus } from '@/types/events';

interface UseOrganizerEventsParams {
  status?: EventStatus;
  page?: number;
  pageSize?: number;
}

export function useOrganizerEvents(params: UseOrganizerEventsParams = {}) {
  const { status, page = 1, pageSize = 20 } = params;

  return useQuery({
    queryKey: ['organizer', 'events', { status, page, pageSize }],
    queryFn: () => organizerEventsApi.getOrganizerEvents({
      status,
      page,
      pageSize,
    }),
    staleTime: 30 * 1000, // 30 seconds
  });
}


