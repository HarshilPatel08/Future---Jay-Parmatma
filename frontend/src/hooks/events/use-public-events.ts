'use client';

import { useQuery } from '@tanstack/react-query';
import { eventsApi } from '@/lib/api/events-api';
import { EventQueryParams } from '@/types/events';

export function usePublicEvents(params: EventQueryParams = {}) {
  const { page = 1, pageSize = 20, ...filters } = params;

  return useQuery({
    queryKey: ['events', 'public', { page, pageSize, ...filters }],
    queryFn: () => eventsApi.getPublicEvents({ page, pageSize, ...filters }),
    staleTime: 60 * 1000, // 1 minute
  });
}


