'use client';

import { useQuery } from '@tanstack/react-query';
import { bookingsApi } from '@/lib/api/bookings-api';
import { BookingStatus } from '@/types/bookings';

interface UseEventBookingsParams {
  eventId: string;
  status?: BookingStatus;
  page?: number;
  pageSize?: number;
}

export function useEventBookings(params: UseEventBookingsParams) {
  const { eventId, status, page = 1, pageSize = 20 } = params;

  return useQuery({
    queryKey: ['organizer', 'events', eventId, 'bookings', { status, page, pageSize }],
    queryFn: () => bookingsApi.getEventBookings(eventId, {
      status: status !== undefined ? status : undefined,
      page,
      pageSize,
    }),
    enabled: !!eventId,
    staleTime: 30 * 1000, // 30 seconds
  });
}


