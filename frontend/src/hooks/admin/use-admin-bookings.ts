'use client';

import { useQuery } from '@tanstack/react-query';
import { adminApi } from '@/lib/api/admin-api';
import { BookingStatus } from '@/types/bookings';

interface UseAdminBookingsParams {
  status?: BookingStatus;
  page?: number;
  pageSize?: number;
}

export function useAdminBookings(params: UseAdminBookingsParams = {}) {
  const { status, page = 1, pageSize = 20 } = params;

  return useQuery({
    queryKey: ['admin', 'bookings', { status, page, pageSize }],
    queryFn: () => adminApi.getAllBookings({
      status: status !== undefined ? status : undefined,
      page,
      pageSize,
    }),
    staleTime: 30 * 1000, // 30 seconds
  });
}


