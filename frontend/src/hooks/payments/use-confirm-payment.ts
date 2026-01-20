'use client';

import { useMutation, useQueryClient } from '@tanstack/react-query';
import { paymentsApi } from '@/lib/api/payments-api';
import { ConfirmPaymentRequest, Payment } from '@/types/payments';
import { useRouter } from 'next/navigation';
import { logger } from '@/lib/logging/logger';

export function useConfirmPayment() {
  const router = useRouter();
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async (request: ConfirmPaymentRequest): Promise<Payment> => {
      logger.debug('Confirming payment', { bookingId: request.bookingId });
      return paymentsApi.confirmPayment(request);
    },
    onSuccess: (data) => {
      logger.info('Payment confirmed successfully', { paymentId: data.id, bookingId: data.bookingId });
      
      // Invalidate bookings and payments queries
      queryClient.invalidateQueries({ queryKey: ['bookings'] });
      queryClient.invalidateQueries({ queryKey: ['payments'] });
      
      // Redirect to success page
      router.push(`/payments/success?paymentId=${data.id}&bookingId=${data.bookingId}`);
    },
    onError: (error: Error) => {
      logger.error('Payment confirmation failed', error);
    },
  });
}


