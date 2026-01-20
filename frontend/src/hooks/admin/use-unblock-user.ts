'use client';

import { useMutation, useQueryClient } from '@tanstack/react-query';
import { adminApi } from '@/lib/api/admin-api';
import { logger } from '@/lib/logging/logger';

export function useUnblockUser(userId: string) {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async () => {
      logger.debug('Unblocking user', { userId });
      return adminApi.unblockUser(userId);
    },
    onSuccess: () => {
      logger.info('User unblocked successfully', { userId });
      
      // Invalidate admin users queries
      queryClient.invalidateQueries({ queryKey: ['admin', 'users'] });
    },
    onError: (error: Error) => {
      logger.error('User unblocking failed', error, { userId });
    },
  });
}


