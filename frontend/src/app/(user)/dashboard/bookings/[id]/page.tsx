'use client';

import { use } from 'react';
import { useRouter } from 'next/navigation';
import { AuthGuard } from '@/components/guards/auth-guard';
import { PermissionGuard } from '@/components/guards/permission-guard';
import { BaseLayout } from '@/components/layouts/base-layout';
import { StatusBadge } from '@/components/dashboard/status-badge';
import { useBooking } from '@/hooks/bookings/use-booking';
import { useCancelBooking } from '@/hooks/bookings/use-cancel-booking';
import { BookingStatus } from '@/types/bookings';
import { format } from 'date-fns';
import Link from 'next/link';
import { CardSkeleton } from '@/components/loading/skeleton';
import { logger } from '@/lib/logging/logger';

interface BookingDetailsPageProps {
  params: Promise<{ id: string }>;
}

export default function BookingDetailsPage({ params }: BookingDetailsPageProps) {
  const { id: bookingId } = use(params);
  const router = useRouter();
  const { data: booking, isLoading, error } = useBooking(bookingId);
  const cancelBookingMutation = useCancelBooking();

  const handleCancel = async () => {
    if (!confirm('Are you sure you want to cancel this booking? This action cannot be undone.')) {
      return;
    }

    try {
      await cancelBookingMutation.mutateAsync({
        bookingId,
        reason: 'User cancellation',
      });
    } catch (error) {
      logger.error('Booking cancellation failed', error as Error);
    }
  };

  if (isLoading) {
    return (
      <AuthGuard>
        <PermissionGuard permission="bookings.read.own">
          <BaseLayout>
            <div className="max-w-4xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
              <CardSkeleton />
            </div>
          </BaseLayout>
        </PermissionGuard>
      </AuthGuard>
    );
  }

  if (error || !booking) {
    return (
      <AuthGuard>
        <PermissionGuard permission="bookings.read.own">
          <BaseLayout>
            <div className="max-w-4xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
              <div className="bg-red-50 border border-red-200 rounded-md p-4">
                <h3 className="text-sm font-medium text-red-800">Booking not found</h3>
                <p className="mt-2 text-sm text-red-700">
                  {(error as Error)?.message || 'The booking you are looking for does not exist.'}
                </p>
                <Link href="/dashboard/bookings" className="mt-4 inline-block text-sm text-red-800 hover:text-red-900">
                  ← Back to Bookings
                </Link>
              </div>
            </div>
          </BaseLayout>
        </PermissionGuard>
      </AuthGuard>
    );
  }

  const formatSeatLabel = (item: typeof booking.items[0]) => {
    return item.section ? `${item.section}-${item.row}${item.seatNumber}` : `${item.row}${item.seatNumber}`;
  };

  const canCancel = booking.status === BookingStatus.Reserved || booking.status === BookingStatus.Draft;
  const canPay = booking.status === BookingStatus.Reserved;

  return (
    <AuthGuard>
      <PermissionGuard permission="bookings.read.own">
        <BaseLayout>
          <div className="max-w-4xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
            <Link
              href="/dashboard/bookings"
              className="text-sm text-blue-600 hover:text-blue-800 mb-4 inline-block"
            >
              ← Back to Bookings
            </Link>

            <div className="bg-white rounded-lg shadow-lg overflow-hidden">
              {/* Header */}
              <div className="bg-gradient-to-r from-blue-600 to-blue-800 px-6 py-8 text-white">
                <div className="flex items-center justify-between">
                  <div>
                    <h1 className="text-3xl font-bold mb-2">Booking Details</h1>
                    <p className="text-blue-100">Booking ID: {booking.id}</p>
                  </div>
                  <StatusBadge status={booking.status} type="booking" />
                </div>
              </div>

              {/* Content */}
              <div className="px-6 py-8 space-y-6">
                {/* Status Timeline */}
                <div>
                  <h2 className="text-lg font-semibold text-gray-900 mb-4">Status Timeline</h2>
                  <div className="space-y-3">
                    <div className="flex items-center gap-3">
                      <div className={`w-2 h-2 rounded-full ${
                        booking.createdAt ? 'bg-green-500' : 'bg-gray-300'
                      }`} />
                      <span className="text-sm text-gray-600">
                        Created {booking.createdAt ? format(new Date(booking.createdAt), 'MMM d, yyyy h:mm a') : 'N/A'}
                      </span>
                    </div>
                    {booking.reservedUntil && (
                      <div className="flex items-center gap-3">
                        <div className={`w-2 h-2 rounded-full ${
                          booking.status === BookingStatus.Reserved ? 'bg-yellow-500' : 'bg-gray-300'
                        }`} />
                        <span className="text-sm text-gray-600">
                          Reserved until {format(new Date(booking.reservedUntil), 'MMM d, yyyy h:mm a')}
                        </span>
                      </div>
                    )}
                    {booking.confirmedAt && (
                      <div className="flex items-center gap-3">
                        <div className={`w-2 h-2 rounded-full ${
                          booking.status === BookingStatus.Confirmed ? 'bg-green-500' : 'bg-gray-300'
                        }`} />
                        <span className="text-sm text-gray-600">
                          Confirmed {format(new Date(booking.confirmedAt), 'MMM d, yyyy h:mm a')}
                        </span>
                      </div>
                    )}
                    {booking.cancelledAt && (
                      <div className="flex items-center gap-3">
                        <div className="w-2 h-2 rounded-full bg-red-500" />
                        <span className="text-sm text-gray-600">
                          Cancelled {format(new Date(booking.cancelledAt), 'MMM d, yyyy h:mm a')}
                        </span>
                      </div>
                    )}
                  </div>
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
                <div className="border-t border-gray-200 pt-6">
                  <div className="flex flex-col sm:flex-row gap-4">
                    {canPay && (
                      <Link
                        href={`/bookings/${booking.id}/pay`}
                        className="inline-flex justify-center items-center px-6 py-3 border border-transparent text-base font-medium rounded-md text-white bg-blue-600 hover:bg-blue-700 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-blue-500"
                      >
                        Proceed to Payment
                      </Link>
                    )}
                    {canCancel && (
                      <button
                        onClick={handleCancel}
                        disabled={cancelBookingMutation.isPending}
                        className="inline-flex justify-center items-center px-6 py-3 border border-gray-300 text-base font-medium rounded-md text-gray-700 bg-white hover:bg-gray-50 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-blue-500 disabled:opacity-50 disabled:cursor-not-allowed"
                      >
                        {cancelBookingMutation.isPending ? 'Cancelling...' : 'Cancel Booking'}
                      </button>
                    )}
                    <Link
                      href={`/bookings/${booking.id}/confirm`}
                      className="inline-flex justify-center items-center px-6 py-3 border border-gray-300 text-base font-medium rounded-md text-gray-700 bg-white hover:bg-gray-50 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-blue-500"
                    >
                      View Full Details
                    </Link>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </BaseLayout>
      </PermissionGuard>
    </AuthGuard>
  );
}


