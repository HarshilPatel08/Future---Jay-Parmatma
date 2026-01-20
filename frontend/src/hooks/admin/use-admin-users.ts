'use client';

import { useQuery } from '@tanstack/react-query';
import { adminApi } from '@/lib/api/admin-api';

interface UseAdminUsersParams {
  page?: number;
  pageSize?: number;
}

export function useAdminUsers(params: UseAdminUsersParams = {}) {
  const { page = 1, pageSize = 20 } = params;

  return useQuery({
    queryKey: ['admin', 'users', { page, pageSize }],
    queryFn: () => adminApi.getAllUsers({
      page,
      pageSize,
    }),
    staleTime: 30 * 1000, // 30 seconds
  });
}


