'use client';

import { useMutation, useQueryClient } from '@tanstack/react-query';
import { bookingsApi } from '@/lib/api/bookings-api';
import { useRouter } from 'next/navigation';
import { logger } from '@/lib/logging/logger';

export function useCancelBooking() {
  const router = useRouter();
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async ({ bookingId, reason }: { bookingId: string; reason?: string }) => {
      logger.debug('Cancelling booking', { bookingId });
      return bookingsApi.cancelBooking(bookingId, reason);
    },
    onSuccess: (data) => {
      logger.info('Booking cancelled successfully', { bookingId: data.id });
      
      // Invalidate bookings queries
      queryClient.invalidateQueries({ queryKey: ['bookings'] });
      
      // Redirect to bookings list
      router.push('/bookings');
    },
    onError: (error: Error) => {
      logger.error('Booking cancellation failed', error);
    },
  });
}


