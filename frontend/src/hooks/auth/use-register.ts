'use client';

import { useMutation } from '@tanstack/react-query';
import { authService } from '@/lib/auth/auth-service';
import { RegisterRequest, RegisterResponse } from '@/types/auth';
import { useRouter } from 'next/navigation';
import { logger } from '@/lib/logging/logger';

export function useRegister() {
  const router = useRouter();

  return useMutation({
    mutationFn: async (data: RegisterRequest): Promise<RegisterResponse> => {
      logger.debug('Registering new user', { email: data.email });
      return authService.register(data);
    },
    onSuccess: (data) => {
      logger.info('User registered successfully', { userId: data.userId, email: data.email });
      
      // Redirect to login page with success message
      router.push('/login?registered=true');
    },
    onError: (error: Error) => {
      logger.error('Registration failed', error);
    },
  });
}


