'use client';

import { useQuery } from '@tanstack/react-query';
import { organizerEventsApi } from '@/lib/api/organizer-events-api';

export function useOrganizerEvent(eventId: string) {
  return useQuery({
    queryKey: ['organizer', 'events', eventId],
    queryFn: () => organizerEventsApi.getOrganizerEvent(eventId),
    enabled: !!eventId,
    staleTime: 30 * 1000, // 30 seconds
  });
}


