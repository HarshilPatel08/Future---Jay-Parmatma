'use client';

import { useQuery } from '@tanstack/react-query';
import { bookingsApi } from '@/lib/api/bookings-api';

export function useBooking(bookingId: string) {
  return useQuery({
    queryKey: ['bookings', bookingId],
    queryFn: () => bookingsApi.getBooking(bookingId),
    enabled: !!bookingId,
    staleTime: 30 * 1000, // 30 seconds (for reservation countdown)
    refetchInterval: (query) => {
      // Refetch every 10 seconds if booking is Reserved (for countdown)
      const data = query.state.data;
      if (data?.status === 1) { // Reserved
        return 10 * 1000;
      }
      return false;
    },
  });
}


