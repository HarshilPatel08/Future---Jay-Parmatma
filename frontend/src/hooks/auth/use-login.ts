'use client';

import { useMutation, useQueryClient } from '@tanstack/react-query';
import { authService } from '@/lib/auth/auth-service';
import { LoginRequest, LoginResponse } from '@/types/auth';
import { useRouter, useSearchParams } from 'next/navigation';
import { logger } from '@/lib/logging/logger';

export function useLogin() {
  const router = useRouter();
  const searchParams = useSearchParams();
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async (credentials: LoginRequest): Promise<LoginResponse> => {
      logger.debug('Logging in user', { email: credentials.email });
      return authService.login(credentials);
    },
    onSuccess: (data) => {
      logger.info('User logged in successfully', { userId: data.user.id });
      
      // Invalidate and refetch user query
      queryClient.setQueryData(['auth', 'user'], data.user);
      
      // Redirect to intended page or dashboard
      const redirect = searchParams.get('redirect') || '/dashboard';
      router.push(redirect);
    },
    onError: (error: Error) => {
      logger.error('Login failed', error);
    },
  });
}


