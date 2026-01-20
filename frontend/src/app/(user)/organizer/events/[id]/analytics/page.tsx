'use client';

import { use } from 'react';
import { AuthGuard } from '@/components/guards/auth-guard';
import { PermissionGuard } from '@/components/guards/permission-guard';
import { BaseLayout } from '@/components/layouts/base-layout';
import { useOrganizerEvent } from '@/hooks/organizer/use-organizer-event';
import { useEventBookings } from '@/hooks/organizer/use-event-bookings';
import { KPICard } from '@/components/organizer/kpi-card';
import Link from 'next/link';
import { CardSkeleton } from '@/components/loading/skeleton';
import { BookingStatus } from '@/types/bookings';

interface EventAnalyticsPageProps {
  params: Promise<{ id: string }>;
}

export default function EventAnalyticsPage({ params }: EventAnalyticsPageProps) {
  const { id: eventId } = use(params);
  const { data: event, isLoading: eventLoading } = useOrganizerEvent(eventId);
  const { data: bookingsData, isLoading: bookingsLoading } = useEventBookings({
    eventId,
    page: 1,
    pageSize: 1000, // Get all bookings for analytics
  });

  if (eventLoading) {
    return (
      <AuthGuard>
        <PermissionGuard permission="analytics.read.event">
          <BaseLayout>
            <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
              <CardSkeleton />
            </div>
          </BaseLayout>
        </PermissionGuard>
      </AuthGuard>
    );
  }

  if (!event) {
    return (
      <AuthGuard>
        <PermissionGuard permission="analytics.read.event">
          <BaseLayout>
            <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
              <div className="bg-red-50 border border-red-200 rounded-md p-4">
                <h3 className="text-sm font-medium text-red-800">Event not found</h3>
                <Link href="/organizer/events" className="mt-4 inline-block text-sm text-red-800 hover:text-red-900">
                  ← Back to Events
                </Link>
              </div>
            </div>
          </BaseLayout>
        </PermissionGuard>
      </AuthGuard>
    );
  }

  const bookings = bookingsData?.data || [];
  const confirmedBookings = bookings.filter((b: any) => b.status === BookingStatus.Confirmed);
  
  const ticketsSold = confirmedBookings.reduce((sum: number, b: any) => sum + (b.items?.length || 0), 0);
  const totalRevenue = confirmedBookings.reduce((sum: number, b: any) => sum + (b.totalAmount?.amount || 0), 0);
  const attendanceRate = event.maximumAttendees > 0 
    ? ((ticketsSold / event.maximumAttendees) * 100).toFixed(1)
    : '0';

  return (
    <AuthGuard>
      <PermissionGuard permission="analytics.read.event">
        <BaseLayout>
          <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
            <Link
              href={`/organizer/events/${eventId}/edit`}
              className="text-sm text-blue-600 hover:text-blue-800 mb-4 inline-block"
            >
              ← Back to Event
            </Link>

            <div className="mb-8">
              <h1 className="text-3xl font-bold text-gray-900">Event Analytics</h1>
              <p className="mt-2 text-gray-600">{event.title}</p>
            </div>

            {/* KPI Cards */}
            <div className="grid grid-cols-1 md:grid-cols-3 gap-6 mb-8">
              <KPICard
                title="Tickets Sold"
                value={ticketsSold}
                loading={bookingsLoading}
                subtitle={`of ${event.maximumAttendees} total`}
                icon={
                  <svg className="h-8 w-8" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                    <path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M15 5v2m0 4v2m0 4v2M5 5a2 2 0 00-2 2v3a2 2 0 002 2h3a2 2 0 002-2V7a2 2 0 00-2-2H5zM5 13a2 2 0 00-2 2v3a2 2 0 002 2h3a2 2 0 002-2v-3a2 2 0 00-2-2H5zM11 5a2 2 0 012-2h3a2 2 0 012 2v3a2 2 0 01-2 2h-3a2 2 0 01-2-2V5zM11 13a2 2 0 012-2h3a2 2 0 012 2v3a2 2 0 01-2 2h-3a2 2 0 01-2-2v-3z" />
                  </svg>
                }
              />
              <KPICard
                title="Total Revenue"
                value={`$${totalRevenue.toFixed(2)}`}
                loading={bookingsLoading}
                icon={
                  <svg className="h-8 w-8" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                    <path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M12 8c-1.657 0-3 .895-3 2s1.343 2 3 2 3 .895 3 2-1.343 2-3 2m0-8c1.11 0 2.08.402 2.599 1M12 8V7m0 1v8m0 0v1m0-1c-1.11 0-2.08-.402-2.599-1M21 12a9 9 0 11-18 0 9 9 0 0118 0z" />
                  </svg>
                }
              />
              <KPICard
                title="Attendance Rate"
                value={`${attendanceRate}%`}
                loading={bookingsLoading}
                icon={
                  <svg className="h-8 w-8" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                    <path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M9 19v-6a2 2 0 00-2-2H5a2 2 0 00-2 2v6a2 2 0 002 2h2a2 2 0 002-2zm0 0V9a2 2 0 012-2h2a2 2 0 012 2v10m-6 0a2 2 0 002 2h2a2 2 0 002-2m0 0V5a2 2 0 012-2h2a2 2 0 012 2v14a2 2 0 01-2 2h-2a2 2 0 01-2-2z" />
                  </svg>
                }
              />
            </div>

            {/* Placeholder for charts */}
            <div className="bg-white rounded-lg shadow p-6">
              <h2 className="text-lg font-semibold text-gray-900 mb-4">Revenue Over Time</h2>
              <div className="h-64 flex items-center justify-center text-gray-500 border-2 border-dashed border-gray-300 rounded">
                Chart visualization coming soon
              </div>
            </div>
          </div>
        </BaseLayout>
      </PermissionGuard>
    </AuthGuard>
  );
}


