import type { Metadata } from 'next';
import { Inter } from 'next/font/google';
import './globals.css';
import { QueryProvider } from '@/components/providers/query-provider';
import { AppAuthProvider } from '@/components/providers/auth-provider';
import { ErrorBoundary } from '@/components/error-boundary';
import { AuthLoadingIndicator } from '@/components/auth/auth-loading-indicator';
import { ToastProvider } from '@/components/toast/toast-provider';

const inter = Inter({ subsets: ['latin'] });

export const metadata: Metadata = {
  title: 'Event Ticketing Platform',
  description: 'Enterprise-grade event ticketing platform',
};

export default function RootLayout({
  children,
}: {
  children: React.ReactNode;
}) {
  return (
    <html lang="en">
      <body className={inter.className}>
        <ErrorBoundary>
          <QueryProvider>
            <AppAuthProvider>
              <ToastProvider>
                <AuthLoadingIndicator />
                {children}
              </ToastProvider>
            </AppAuthProvider>
          </QueryProvider>
        </ErrorBoundary>
      </body>
    </html>
  );
}
