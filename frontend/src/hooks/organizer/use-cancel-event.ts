'use client';

import { useMutation, useQueryClient } from '@tanstack/react-query';
import { organizerEventsApi } from '@/lib/api/organizer-events-api';
import { logger } from '@/lib/logging/logger';

export function useCancelEvent(eventId: string) {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async (reason: string) => {
      logger.debug('Cancelling event', { eventId, reason });
      return organizerEventsApi.cancelEvent(eventId, reason);
    },
    onSuccess: (data) => {
      logger.info('Event cancelled successfully', { eventId: data.id });
      
      // Invalidate organizer events queries
      queryClient.invalidateQueries({ queryKey: ['organizer', 'events'] });
      queryClient.invalidateQueries({ queryKey: ['organizer', 'events', eventId] });
    },
    onError: (error: Error) => {
      logger.error('Event cancellation failed', error, { eventId });
    },
  });
}


