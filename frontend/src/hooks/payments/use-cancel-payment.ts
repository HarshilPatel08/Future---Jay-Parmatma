'use client';

import { useMutation, useQueryClient } from '@tanstack/react-query';
import { paymentsApi } from '@/lib/api/payments-api';
import { useRouter } from 'next/navigation';
import { logger } from '@/lib/logging/logger';

export function useCancelPayment() {
  const router = useRouter();
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async ({ bookingId, reason }: { bookingId: string; reason?: string }) => {
      logger.debug('Cancelling payment', { bookingId });
      return paymentsApi.cancelPayment(bookingId, reason);
    },
    onSuccess: (data) => {
      logger.info('Payment cancelled successfully', { paymentId: data.id, bookingId: data.bookingId });
      
      // Invalidate bookings and payments queries
      queryClient.invalidateQueries({ queryKey: ['bookings'] });
      queryClient.invalidateQueries({ queryKey: ['payments'] });
      
      // Redirect to cancel page
      router.push(`/payments/cancel?bookingId=${data.bookingId}`);
    },
    onError: (error: Error) => {
      logger.error('Payment cancellation failed', error);
    },
  });
}


