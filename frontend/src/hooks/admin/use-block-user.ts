'use client';

import { useMutation, useQueryClient } from '@tanstack/react-query';
import { adminApi } from '@/lib/api/admin-api';
import { logger } from '@/lib/logging/logger';

export function useBlockUser(userId: string) {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async (reason?: string) => {
      logger.debug('Blocking user', { userId, reason });
      return adminApi.blockUser(userId, reason);
    },
    onSuccess: () => {
      logger.info('User blocked successfully', { userId });
      
      // Invalidate admin users queries
      queryClient.invalidateQueries({ queryKey: ['admin', 'users'] });
    },
    onError: (error: Error) => {
      logger.error('User blocking failed', error, { userId });
    },
  });
}


