'use client';

import { useMutation, useQueryClient } from '@tanstack/react-query';
import { adminEventsApi, RejectEventRequest } from '@/lib/api/admin-events-api';
import { logger } from '@/lib/logging/logger';

export function useRejectEvent(eventId: string) {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async (request: RejectEventRequest) => {
      logger.debug('Rejecting event', { eventId, reason: request.reason });
      return adminEventsApi.rejectEvent(eventId, request);
    },
    onSuccess: (data) => {
      logger.info('Event rejected successfully', { eventId: data.id });
      
      // Invalidate admin events queries
      queryClient.invalidateQueries({ queryKey: ['admin', 'events'] });
      queryClient.invalidateQueries({ queryKey: ['admin', 'events', 'pending'] });
    },
    onError: (error: Error) => {
      logger.error('Event rejection failed', error, { eventId });
    },
  });
}


