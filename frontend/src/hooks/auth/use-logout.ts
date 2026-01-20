'use client';

import { useMutation, useQueryClient } from '@tanstack/react-query';
import { authService } from '@/lib/auth/auth-service';
import { useRouter } from 'next/navigation';
import { logger } from '@/lib/logging/logger';

export function useLogout() {
  const router = useRouter();
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async (): Promise<void> => {
      logger.debug('Logging out user');
      return authService.logout();
    },
    onSuccess: () => {
      logger.info('User logged out successfully');
      
      // Clear all queries
      queryClient.clear();
      
      // Redirect to login
      router.push('/login');
    },
    onError: (error: Error) => {
      logger.error('Logout failed', error);
      // Even if logout fails, clear local state
      queryClient.clear();
      router.push('/login');
    },
  });
}


