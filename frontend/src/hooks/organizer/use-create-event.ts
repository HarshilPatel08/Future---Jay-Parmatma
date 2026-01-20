'use client';

import { useMutation, useQueryClient } from '@tanstack/react-query';
import { organizerEventsApi } from '@/lib/api/organizer-events-api';
import { CreateEventRequest } from '@/types/organizer-events';
import { useRouter } from 'next/navigation';
import { logger } from '@/lib/logging/logger';

export function useCreateEvent() {
  const router = useRouter();
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async (request: CreateEventRequest) => {
      logger.debug('Creating event', { title: request.title });
      return organizerEventsApi.createEvent(request);
    },
    onSuccess: (data) => {
      logger.info('Event created successfully', { eventId: data.id });
      
      // Invalidate organizer events queries
      queryClient.invalidateQueries({ queryKey: ['organizer', 'events'] });
      
      // Redirect to event edit page
      router.push(`/organizer/events/${data.id}/edit`);
    },
    onError: (error: Error) => {
      logger.error('Event creation failed', error);
    },
  });
}


