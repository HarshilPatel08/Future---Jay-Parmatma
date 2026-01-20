'use client';

import { useMutation } from '@tanstack/react-query';
import { paymentsApi } from '@/lib/api/payments-api';
import { CreatePaymentIntentRequest, CreatePaymentIntentResponse } from '@/types/payments';
import { logger } from '@/lib/logging/logger';

export function useCreatePaymentIntent() {
  return useMutation({
    mutationFn: async (request: CreatePaymentIntentRequest): Promise<CreatePaymentIntentResponse> => {
      logger.debug('Creating payment intent', { bookingId: request.bookingId });
      return paymentsApi.createPaymentIntent(request);
    },
    onError: (error: Error) => {
      logger.error('Payment intent creation failed', error);
    },
  });
}


