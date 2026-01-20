'use client';

import { useEffect } from 'react';
import { useRouter } from 'next/navigation';
import { AuthGuard } from '@/components/guards/auth-guard';
import { BaseLayout } from '@/components/layouts/base-layout';
import { SummaryCard } from '@/components/dashboard/summary-card';
import { useUserBookings } from '@/hooks/bookings/use-user-bookings';
import { useUserPayments } from '@/hooks/payments/use-user-payments';
import { BookingStatus } from '@/types/bookings';
import { PaymentStatus } from '@/types/payments';
import { format } from 'date-fns';
import Link from 'next/link';
import { StatusBadge } from '@/components/dashboard/status-badge';
import { CardSkeleton } from '@/components/loading/skeleton';

export default function DashboardPage() {
  const router = useRouter();
  
  // Fetch recent bookings (first page, all statuses)
  const { data: bookingsData, isLoading: bookingsLoading } = useUserBookings({ page: 1, pageSize: 5 });
  
  // Fetch payments for summary
  const { data: paymentsData, isLoading: paymentsLoading } = useUserPayments({ page: 1, pageSize: 1 });

  // Calculate summary stats
  const totalBookings = bookingsData?.pagination?.totalCount || 0;
  const upcomingBookings = bookingsData?.data?.filter(
    (b: any) => b.status === BookingStatus.Reserved || b.status === BookingStatus.Confirmed
  ).length || 0;
  const completedPayments = paymentsData?.pagination?.totalCount || 0;

  const recentBookings = bookingsData?.data || [];

  return (
    <AuthGuard>
      <BaseLayout>
        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
          <div className="mb-8">
            <h1 className="text-3xl font-bold text-gray-900">Dashboard</h1>
            <p className="mt-2 text-gray-600">Welcome back! Here's an overview of your activity.</p>
          </div>

          {/* Summary Cards */}
          <div className="grid grid-cols-1 md:grid-cols-3 gap-6 mb-8">
            <SummaryCard
              title="Total Bookings"
              value={totalBookings}
              loading={bookingsLoading}
              icon={
                <svg className="h-8 w-8" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M9 5H7a2 2 0 00-2 2v12a2 2 0 002 2h10a2 2 0 002-2V7a2 2 0 00-2-2h-2M9 5a2 2 0 002 2h2a2 2 0 002-2M9 5a2 2 0 012-2h2a2 2 0 012 2" />
                </svg>
              }
            />
            <SummaryCard
              title="Upcoming Events"
              value={upcomingBookings}
              loading={bookingsLoading}
              icon={
                <svg className="h-8 w-8" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M8 7V3m8 4V3m-9 8h10M5 21h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v12a2 2 0 002 2z" />
                </svg>
              }
            />
            <SummaryCard
              title="Completed Payments"
              value={completedPayments}
              loading={paymentsLoading}
              icon={
                <svg className="h-8 w-8" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M9 12l2 2 4-4m6 2a9 9 0 11-18 0 9 9 0 0118 0z" />
                </svg>
              }
            />
          </div>

          {/* Recent Bookings */}
          <div className="bg-white rounded-lg shadow">
            <div className="px-6 py-4 border-b border-gray-200 flex justify-between items-center">
              <h2 className="text-lg font-semibold text-gray-900">Recent Bookings</h2>
              <Link
                href="/dashboard/bookings"
                className="text-sm text-blue-600 hover:text-blue-800"
              >
                View all →
              </Link>
            </div>

            {bookingsLoading ? (
              <div className="p-6">
                <CardSkeleton count={3} />
              </div>
            ) : recentBookings.length === 0 ? (
              <div className="p-12 text-center">
                <p className="text-gray-500">No bookings yet.</p>
                <Link
                  href="/events"
                  className="mt-4 inline-block text-sm text-blue-600 hover:text-blue-800"
                >
                  Browse Events →
                </Link>
              </div>
            ) : (
              <div className="divide-y divide-gray-200">
                {recentBookings.map((booking: any) => (
                  <Link
                    key={booking.id}
                    href={`/dashboard/bookings/${booking.id}`}
                    className="block px-6 py-4 hover:bg-gray-50 transition-colors"
                  >
                    <div className="flex items-center justify-between">
                      <div className="flex-1">
                        <div className="flex items-center gap-3">
                          <StatusBadge status={booking.status} type="booking" />
                          <span className="text-sm font-medium text-gray-900">
                            Booking #{booking.id.substring(0, 8)}
                          </span>
                        </div>
                        <div className="mt-2 text-sm text-gray-600">
                          {booking.items?.length || 0} {booking.items?.length === 1 ? 'seat' : 'seats'} •{' '}
                          {booking.totalAmount?.currency} ${booking.totalAmount?.amount?.toFixed(2)}
                        </div>
                        {booking.createdAt && (
                          <div className="mt-1 text-xs text-gray-500">
                            {format(new Date(booking.createdAt), 'MMM d, yyyy')}
                          </div>
                        )}
                      </div>
                      <svg
                        className="h-5 w-5 text-gray-400"
                        fill="none"
                        stroke="currentColor"
                        viewBox="0 0 24 24"
                      >
                        <path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M9 5l7 7-7 7" />
                      </svg>
                    </div>
                  </Link>
                ))}
              </div>
            )}
          </div>
        </div>
      </BaseLayout>
    </AuthGuard>
  );
}


