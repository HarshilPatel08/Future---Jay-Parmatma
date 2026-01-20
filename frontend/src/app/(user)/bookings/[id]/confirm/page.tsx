'use client';

import { use, useEffect } from 'react';
import { useRouter } from 'next/navigation';
import { useBooking } from '@/hooks/bookings/use-booking';
import { useCancelBooking } from '@/hooks/bookings/use-cancel-booking';
import { AuthGuard } from '@/components/guards/auth-guard';
import { BaseLayout } from '@/components/layouts/base-layout';
import { ReservationCountdown } from '@/components/bookings/reservation-countdown';
import { CardSkeleton } from '@/components/loading/skeleton';
import { BookingStatus } from '@/types/bookings';
import { format } from 'date-fns';
import Link from 'next/link';
import { logger } from '@/lib/logging/logger';

interface BookingConfirmPageProps {
  params: Promise<{ id: string }>;
}

export default function BookingConfirmPage({ params }: BookingConfirmPageProps) {
  const { id: bookingId } = use(params);
  const router = useRouter();
  const { data: booking, isLoading, error } = useBooking(bookingId);
  const cancelBookingMutation = useCancelBooking();

  useEffect(() => {
    if (error) {
      logger.error('Error loading booking', error as Error, { bookingId });
    }
  }, [error, bookingId]);

  const handleReservationExpired = () => {
    // Redirect back to event booking page
    if (booking) {
      router.push(`/events/${booking.eventId}/book`);
    }
  };

  const handleCancel = async () => {
    if (confirm('Are you sure you want to cancel this booking?')) {
      cancelBookingMutation.mutate({ bookingId, reason: 'User cancellation' });
    }
  };

  const handleProceedToPayment = () => {
    router.push(`/bookings/${bookingId}/pay`);
  };

  if (isLoading) {
    return (
      <AuthGuard>
        <BaseLayout>
          <div className="max-w-4xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
            <CardSkeleton />
          </div>
        </BaseLayout>
      </AuthGuard>
    );
  }

  if (error || !booking) {
    return (
      <AuthGuard>
        <BaseLayout>
          <div className="max-w-4xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
            <div className="bg-red-50 border border-red-200 rounded-md p-4">
              <h3 className="text-sm font-medium text-red-800">Booking not found</h3>
              <p className="mt-2 text-sm text-red-700">
                {(error as Error)?.message || 'The booking you are looking for does not exist.'}
              </p>
              <Link href="/bookings" className="mt-4 inline-block text-sm text-red-800 hover:text-red-900">
                ← Back to My Bookings
              </Link>
            </div>
          </div>
        </BaseLayout>
      </AuthGuard>
    );
  }

  const reservedUntil = booking.reservedUntil ? new Date(booking.reservedUntil) : null;
  const isReserved = booking.status === BookingStatus.Reserved;
  const isConfirmed = booking.status === BookingStatus.Confirmed;
  const isCancelled = booking.status === BookingStatus.Cancelled;

  const formatSeatLabel = (seat: typeof booking.items[0]['seat']) => {
    return seat.section ? `${seat.section}-${seat.row}${seat.number}` : `${seat.row}${seat.number}`;
  };

  return (
    <AuthGuard>
      <BaseLayout>
        <div className="max-w-4xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
          <Link
            href="/bookings"
            className="text-sm text-blue-600 hover:text-blue-800 mb-4 inline-block"
          >
            ← Back to My Bookings
          </Link>

          <div className="bg-white rounded-lg shadow-lg overflow-hidden">
            {/* Header */}
            <div className="bg-gradient-to-r from-blue-600 to-blue-800 px-6 py-8 text-white">
              <h1 className="text-3xl font-bold mb-2">Booking Confirmation</h1>
              <p className="text-blue-100">Booking ID: {booking.id}</p>
            </div>

            {/* Content */}
            <div className="px-6 py-8 space-y-6">
              {/* Reservation Countdown */}
              {isReserved && reservedUntil && (
                <ReservationCountdown
                  reservedUntil={reservedUntil}
                  onExpired={handleReservationExpired}
                />
              )}

              {/* Status Badge */}
              <div className="flex items-center gap-2">
                <span
                  className={`px-3 py-1 text-sm font-medium rounded-full ${
                    isReserved
                      ? 'bg-yellow-100 text-yellow-800'
                      : isConfirmed
                      ? 'bg-green-100 text-green-800'
                      : isCancelled
                      ? 'bg-red-100 text-red-800'
                      : 'bg-gray-100 text-gray-800'
                  }`}
                >
                  {isReserved
                    ? 'Reserved'
                    : isConfirmed
                    ? 'Confirmed'
                    : isCancelled
                    ? 'Cancelled'
                    : 'Draft'}
                </span>
                {booking.createdAt && (
                  <span className="text-sm text-gray-500">
                    Created {format(new Date(booking.createdAt), 'MMM d, yyyy')}
                  </span>
                )}
              </div>

              {/* Booking Details */}
              <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
                <div>
                  <h3 className="text-sm font-medium text-gray-500 mb-2">Event</h3>
                  <p className="text-gray-900">
                    <Link
                      href={`/events/${booking.eventId}`}
                      className="text-blue-600 hover:text-blue-800"
                    >
                      View Event →
                    </Link>
                  </p>
                </div>

                <div>
                  <h3 className="text-sm font-medium text-gray-500 mb-2">Total Amount</h3>
                  <p className="text-2xl font-bold text-gray-900">
                    {booking.totalAmount.currency} ${booking.totalAmount.amount.toFixed(2)}
                  </p>
                </div>
              </div>

              {/* Selected Seats */}
              <div>
                <h3 className="text-sm font-medium text-gray-500 mb-2">
                  Selected Seats ({booking.items.length})
                </h3>
                <div className="flex flex-wrap gap-2">
                  {booking.items.map((item, index) => (
                    <div
                      key={index}
                      className="px-3 py-2 bg-gray-50 rounded-md border border-gray-200"
                    >
                      <div className="text-sm font-medium text-gray-900">
                        {formatSeatLabel(item)}
                      </div>
                      <div className="text-xs text-gray-500">
                        {item.price.currency} ${item.price.amount.toFixed(2)}
                      </div>
                    </div>
                  ))}
                </div>
              </div>

              {/* Actions */}
              {isReserved && (
                <div className="border-t border-gray-200 pt-6 space-y-4">
                  <button
                    onClick={handleProceedToPayment}
                    className="w-full md:w-auto inline-flex justify-center items-center px-6 py-3 border border-transparent text-base font-medium rounded-md text-white bg-blue-600 hover:bg-blue-700 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-blue-500"
                  >
                    Proceed to Payment
                  </button>
                  <button
                    onClick={handleCancel}
                    disabled={cancelBookingMutation.isPending}
                    className="ml-4 w-full md:w-auto inline-flex justify-center items-center px-6 py-3 border border-gray-300 text-base font-medium rounded-md text-gray-700 bg-white hover:bg-gray-50 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-blue-500 disabled:opacity-50 disabled:cursor-not-allowed"
                  >
                    {cancelBookingMutation.isPending ? 'Cancelling...' : 'Cancel Booking'}
                  </button>
                </div>
              )}

              {isConfirmed && (
                <div className="border-t border-gray-200 pt-6">
                  <div className="bg-green-50 border border-green-200 rounded-md p-4">
                    <div className="flex items-center">
                      <svg
                        className="h-5 w-5 text-green-400 mr-2"
                        viewBox="0 0 20 20"
                        fill="currentColor"
                      >
                        <path
                          fillRule="evenodd"
                          d="M10 18a8 8 0 100-16 8 8 0 000 16zm3.707-9.293a1 1 0 00-1.414-1.414L9 10.586 7.707 9.293a1 1 0 00-1.414 1.414l2 2a1 1 0 001.414 0l4-4z"
                          clipRule="evenodd"
                        />
                      </svg>
                      <p className="text-sm font-medium text-green-800">
                        Your booking has been confirmed!
                      </p>
                    </div>
                  </div>
                </div>
              )}

              {isCancelled && (
                <div className="border-t border-gray-200 pt-6">
                  <div className="bg-red-50 border border-red-200 rounded-md p-4">
                    <p className="text-sm font-medium text-red-800">
                      This booking has been cancelled.
                      {booking.cancellationReason && (
                        <span className="block mt-1 text-red-700">
                          Reason: {booking.cancellationReason}
                        </span>
                      )}
                    </p>
                  </div>
                </div>
              )}
            </div>
          </div>
        </div>
      </BaseLayout>
    </AuthGuard>
  );
}

