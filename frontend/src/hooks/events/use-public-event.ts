'use client';

import { useQuery } from '@tanstack/react-query';
import { eventsApi } from '@/lib/api/events-api';

export function usePublicEvent(eventId: string) {
  return useQuery({
    queryKey: ['events', 'public', eventId],
    queryFn: () => eventsApi.getPublicEvent(eventId),
    enabled: !!eventId,
    staleTime: 5 * 60 * 1000, // 5 minutes
  });
}


