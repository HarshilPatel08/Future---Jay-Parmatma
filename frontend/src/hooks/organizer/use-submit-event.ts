'use client';

import { useMutation, useQueryClient } from '@tanstack/react-query';
import { organizerEventsApi } from '@/lib/api/organizer-events-api';
import { logger } from '@/lib/logging/logger';

export function useSubmitEvent(eventId: string) {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async () => {
      logger.debug('Submitting event for approval', { eventId });
      return organizerEventsApi.submitEventForApproval(eventId);
    },
    onSuccess: (data) => {
      logger.info('Event submitted for approval successfully', { eventId: data.id });
      
      // Invalidate organizer events queries
      queryClient.invalidateQueries({ queryKey: ['organizer', 'events'] });
      queryClient.invalidateQueries({ queryKey: ['organizer', 'events', eventId] });
    },
    onError: (error: Error) => {
      logger.error('Event submission failed', error, { eventId });
    },
  });
}


