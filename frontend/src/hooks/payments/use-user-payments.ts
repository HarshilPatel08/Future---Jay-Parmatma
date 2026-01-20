'use client';

import { useQuery } from '@tanstack/react-query';
import { paymentsApi } from '@/lib/api/payments-api';
import { PaymentStatus } from '@/types/payments';

interface UseUserPaymentsParams {
  status?: PaymentStatus;
  page?: number;
  pageSize?: number;
}

export function useUserPayments(params: UseUserPaymentsParams = {}) {
  const { status, page = 1, pageSize = 20 } = params;

  return useQuery({
    queryKey: ['payments', 'user', { status, page, pageSize }],
    queryFn: () => paymentsApi.getUserPayments({
      status: status !== undefined ? status : undefined,
      page,
      pageSize,
    }),
    staleTime: 30 * 1000, // 30 seconds
  });
}


