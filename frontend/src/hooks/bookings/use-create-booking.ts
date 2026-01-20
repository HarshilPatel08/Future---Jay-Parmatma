'use client';

import { useMutation, useQueryClient } from '@tanstack/react-query';
import { bookingsApi } from '@/lib/api/bookings-api';
import { CreateBookingRequest, CreateBookingResponse } from '@/types/bookings';
import { useRouter } from 'next/navigation';
import { logger } from '@/lib/logging/logger';

export function useCreateBooking() {
  const router = useRouter();
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async (request: CreateBookingRequest): Promise<CreateBookingResponse> => {
      logger.debug('Creating booking', { eventId: request.eventId });
      return bookingsApi.createBooking(request);
    },
    onSuccess: (data) => {
      logger.info('Booking created successfully', { bookingId: data.booking.id });
      
      // Invalidate bookings queries
      queryClient.invalidateQueries({ queryKey: ['bookings'] });
      
      // Redirect to confirmation page
      router.push(`/bookings/${data.booking.id}/confirm`);
    },
    onError: (error: Error) => {
      logger.error('Booking creation failed', error);
    },
  });
}


