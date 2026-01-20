'use client';

import { useMutation, useQueryClient } from '@tanstack/react-query';
import { adminEventsApi, ApproveEventRequest } from '@/lib/api/admin-events-api';
import { logger } from '@/lib/logging/logger';

export function useApproveEvent(eventId: string) {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async (request?: ApproveEventRequest) => {
      logger.debug('Approving event', { eventId });
      return adminEventsApi.approveEvent(eventId, request);
    },
    onSuccess: (data) => {
      logger.info('Event approved successfully', { eventId: data.id });
      
      // Invalidate admin events queries
      queryClient.invalidateQueries({ queryKey: ['admin', 'events'] });
      queryClient.invalidateQueries({ queryKey: ['admin', 'events', 'pending'] });
    },
    onError: (error: Error) => {
      logger.error('Event approval failed', error, { eventId });
    },
  });
}


