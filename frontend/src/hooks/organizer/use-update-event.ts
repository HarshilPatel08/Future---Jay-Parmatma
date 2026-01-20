'use client';

import { useMutation, useQueryClient } from '@tanstack/react-query';
import { organizerEventsApi } from '@/lib/api/organizer-events-api';
import { UpdateEventRequest } from '@/types/organizer-events';
import { logger } from '@/lib/logging/logger';

export function useUpdateEvent(eventId: string) {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async (request: UpdateEventRequest) => {
      logger.debug('Updating event', { eventId });
      return organizerEventsApi.updateEvent(eventId, request);
    },
    onSuccess: (data) => {
      logger.info('Event updated successfully', { eventId: data.id });
      
      // Invalidate organizer events queries
      queryClient.invalidateQueries({ queryKey: ['organizer', 'events'] });
      queryClient.invalidateQueries({ queryKey: ['organizer', 'events', eventId] });
    },
    onError: (error: Error) => {
      logger.error('Event update failed', error, { eventId });
    },
  });
}


