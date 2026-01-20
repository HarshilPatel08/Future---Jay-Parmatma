'use client';

import { useSearchParams, useRouter } from 'next/navigation';
import { useEffect } from 'react';
import { AuthGuard } from '@/components/guards/auth-guard';
import { BaseLayout } from '@/components/layouts/base-layout';
import { useBooking } from '@/hooks/bookings/use-booking';
import { CardSkeleton } from '@/components/loading/skeleton';
import Link from 'next/link';
import { format } from 'date-fns';

export default function PaymentSuccessPage() {
  const searchParams = useSearchParams();
  const router = useRouter();
  const paymentId = searchParams.get('paymentId');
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
            {/* Success Header */}
            <div className="bg-gradient-to-r from-green-600 to-green-800 px-6 py-8 text-white text-center">
              <div className="mx-auto flex items-center justify-center h-16 w-16 rounded-full bg-green-100 mb-4">
                <svg
                  className="h-8 w-8 text-green-600"
                  fill="none"
                  stroke="currentColor"
                  viewBox="0 0 24 24"
                >
                  <path
                    strokeLinecap="round"
                    strokeLinejoin="round"
                    strokeWidth="2"
                    d="M5 13l4 4L19 7"
                  />
                </svg>
              </div>
              <h1 className="text-3xl font-bold mb-2">Payment Successful!</h1>
              <p className="text-green-100">Your booking has been confirmed</p>
            </div>

            {/* Content */}
            <div className="px-6 py-8 space-y-6">
              {booking && (
                <>
                  <div className="bg-green-50 border border-green-200 rounded-md p-4">
                    <p className="text-sm font-medium text-green-800">
                      Payment ID: {paymentId || 'N/A'}
                    </p>
                    <p className="text-sm text-green-700 mt-1">
                      Booking ID: {booking.id}
                    </p>
                  </div>

                  <div className="border-t border-gray-200 pt-6">
                    <h2 className="text-lg font-semibold text-gray-900 mb-4">Booking Details</h2>
                    <div className="space-y-3">
                      <div className="flex justify-between">
                        <span className="text-gray-600">Total Amount</span>
                        <span className="text-gray-900 font-semibold">
                          {booking.totalAmount.currency} ${booking.totalAmount.amount.toFixed(2)}
                        </span>
                      </div>
                      <div className="flex justify-between">
                        <span className="text-gray-600">Seats</span>
                        <span className="text-gray-900">{booking.items.length}</span>
                      </div>
                      {booking.confirmedAt && (
                        <div className="flex justify-between">
                          <span className="text-gray-600">Confirmed At</span>
                          <span className="text-gray-900">
                            {format(new Date(booking.confirmedAt), 'MMM d, yyyy h:mm a')}
                          </span>
                        </div>
                      )}
                    </div>
                  </div>
                </>
              )}

              <div className="border-t border-gray-200 pt-6">
                <div className="flex flex-col sm:flex-row gap-4">
                  {booking && (
                    <Link
                      href={`/bookings/${booking.id}/confirm`}
                      className="flex-1 inline-flex justify-center items-center px-6 py-3 border border-transparent text-base font-medium rounded-md text-white bg-blue-600 hover:bg-blue-700 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-blue-500"
                    >
                      View Booking Details
                    </Link>
                  )}
                  <Link
                    href="/bookings"
                    className="flex-1 inline-flex justify-center items-center px-6 py-3 border border-gray-300 text-base font-medium rounded-md text-gray-700 bg-white hover:bg-gray-50 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-blue-500"
                  >
                    My Bookings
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


