'use client';

import { useAuth } from '@/lib/auth/auth-context';

export function AuthLoadingIndicator() {
  const { isLoading } = useAuth();

  if (!isLoading) {
    return null;
  }

  return (
    <div className="fixed top-0 left-0 right-0 z-50">
      <div className="h-1 bg-blue-600 animate-pulse" />
    </div>
  );
}


