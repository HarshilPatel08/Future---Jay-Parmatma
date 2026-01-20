'use client';

import { useQuery } from '@tanstack/react-query';
import { adminApi } from '@/lib/api/admin-api';
import { PaymentStatus, PaymentProvider } from '@/types/payments';

interface UseAdminPaymentsParams {
  status?: PaymentStatus;
  provider?: PaymentProvider;
  page?: number;
  pageSize?: number;
}

export function useAdminPayments(params: UseAdminPaymentsParams = {}) {
  const { status, provider, page = 1, pageSize = 20 } = params;

  return useQuery({
    queryKey: ['admin', 'payments', { status, provider, page, pageSize }],
    queryFn: () => adminApi.getAllPayments({
      status: status !== undefined ? status : undefined,
      provider: provider !== undefined ? provider : undefined,
      page,
      pageSize,
    }),
    staleTime: 30 * 1000, // 30 seconds
  });
}


