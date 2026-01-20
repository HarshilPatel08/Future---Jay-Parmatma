'use client';

import { useSearchParams, useRouter } from 'next/navigation';
import { useEffect } from 'react';
import { AuthGuard } from '@/components/guards/auth-guard';
import { BaseLayout } from '@/components/layouts/base-layout';
import { useBooking } from '@/hooks/bookings/use-booking';
import { CardSkeleton } from '@/components/loading/skeleton';
import Link from 'next/link';

export default function PaymentCancelPage() {
  const searchParams = useSearchParams();
  const router = useRouter();
  const bookingId = searchParams.get('bookingId');

  const { data: booking, isLoading } = useBooking(bookingId || '');

  useEffect(() => {
    // Redirect if no booking ID
    if (!bookingId && !isLoading) {
      router.push('/bookings');
    }
  }, [bookingId, isLoading, router]);

  if (isLoading) {
    return (
      <AuthGuard>
        <BaseLayout>
          <div className="max-w-2xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
            <CardSkeleton />
          </div>
        </BaseLayout>
      </AuthGuard>
    );
  }

  return (
    <AuthGuard>
      <BaseLayout>
        <div className="max-w-2xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
          <div className="bg-white rounded-lg shadow-lg overflow-hidden">
            {/* Cancel Header */}
            <div className="bg-gradient-to-r from-yellow-600 to-yellow-800 px-6 py-8 text-white text-center">
              <div className="mx-auto flex items-center justify-center h-16 w-16 rounded-full bg-yellow-100 mb-4">
                <svg
                  className="h-8 w-8 text-yellow-600"
                  fill="none"
                  stroke="currentColor"
                  viewBox="0 0 24 24"
                >
                  <path
                    strokeLinecap="round"
                    strokeLinejoin="round"
                    strokeWidth="2"
                    d="M6 18L18 6M6 6l12 12"
                  />
                </svg>
              </div>
              <h1 className="text-3xl font-bold mb-2">Payment Cancelled</h1>
              <p className="text-yellow-100">Your payment was not processed</p>
            </div>

            {/* Content */}
            <div className="px-6 py-8 space-y-6">
              {booking && (
                <div className="bg-yellow-50 border border-yellow-200 rounded-md p-4">
                  <p className="text-sm font-medium text-yellow-800">
                    Booking ID: {booking.id}
                  </p>
                  <p className="text-sm text-yellow-700 mt-1">
                    Your booking reservation may have expired. Please select seats again if you wish to continue.
                  </p>
                </div>
              )}

              <div className="border-t border-gray-200 pt-6">
                <h2 className="text-lg font-semibold text-gray-900 mb-4">What happened?</h2>
                <p className="text-gray-600 mb-4">
                  Your payment was cancelled before completion. No charges were made to your account.
                </p>
                <ul className="list-disc list-inside space-y-2 text-gray-600">
                  <li>Your booking reservation may have expired</li>
                  <li>You may have cancelled the payment process</li>
                  <li>The payment session may have timed out</li>
                </ul>
              </div>

              <div className="border-t border-gray-200 pt-6">
                <div className="flex flex-col sm:flex-row gap-4">
                  {booking && (
                    <Link
                      href={`/events/${booking.eventId}/book`}
                      className="flex-1 inline-flex justify-center items-center px-6 py-3 border border-transparent text-base font-medium rounded-md text-white bg-blue-600 hover:bg-blue-700 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-blue-500"
                    >
                      Try Again
                    </Link>
                  )}
                  <Link
                    href="/events"
                    className="flex-1 inline-flex justify-center items-center px-6 py-3 border border-gray-300 text-base font-medium rounded-md text-gray-700 bg-white hover:bg-gray-50 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-blue-500"
                  >
                    Browse Events
                  </Link>
                </div>
              </div>
            </div>
          </div>
        </div>
      </BaseLayout>
    </AuthGuard>
  );
}


