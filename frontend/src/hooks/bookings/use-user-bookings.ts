'use client';

import { useQuery } from '@tanstack/react-query';
import { bookingsApi } from '@/lib/api/bookings-api';
import { BookingStatus } from '@/types/bookings';

interface UseUserBookingsParams {
  status?: BookingStatus;
  page?: number;
  pageSize?: number;
}

export function useUserBookings(params: UseUserBookingsParams = {}) {
  const { status, page = 1, pageSize = 20 } = params;

  return useQuery({
    queryKey: ['bookings', 'user', { status, page, pageSize }],
    queryFn: () => bookingsApi.getUserBookings({
      status: status !== undefined ? status : undefined,
      page,
      pageSize,
    }),
    staleTime: 30 * 1000, // 30 seconds
  });
}

