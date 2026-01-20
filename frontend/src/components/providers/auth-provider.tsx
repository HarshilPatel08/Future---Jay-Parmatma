'use client';

import { AuthProvider } from '@/lib/auth/auth-context';

export function AppAuthProvider({ children }: { children: React.ReactNode }) {
  return <AuthProvider>{children}</AuthProvider>;
}


