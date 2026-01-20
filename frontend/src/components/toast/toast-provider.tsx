'use client';

import { useEffect, ReactNode } from 'react';
import { useToast, ToastContainer } from './toast-container';
import { toast as toastHelper } from './toast-container';

export function ToastProvider({ children }: { children: ReactNode }) {
  const { toasts, addToast, removeToast } = useToast();

  useEffect(() => {
    const handleToast = (event: CustomEvent) => {
      addToast(event.detail);
    };

    window.addEventListener('toast', handleToast as EventListener);

    return () => {
      window.removeEventListener('toast', handleToast as EventListener);
    };
  }, [addToast]);

  // Make toast helper available globally
  useEffect(() => {
    (window as any).toast = toastHelper;
  }, []);

  return (
    <>
      {children}
      <ToastContainer toasts={toasts} onRemove={removeToast} />
    </>
  );
}


