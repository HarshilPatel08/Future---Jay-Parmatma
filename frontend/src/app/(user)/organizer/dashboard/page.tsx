'use client';

import { useMemo } from 'react';
import { AuthGuard } from '@/components/guards/auth-guard';
import { PermissionGuard } from '@/components/guards/permission-guard';
import { BaseLayout } from '@/components/layouts/base-layout';
import { KPICard } from '@/components/organizer/kpi-card';
import { useOrganizerEvents } from '@/hooks/organizer/use-organizer-events';
import { useEventBookings } from '@/hooks/organizer/use-event-bookings';
import { EventStatus, EventListItem } from '@/types/events';
import { BookingStatus } from '@/types/bookings';
import { format } from 'date-fns';
import Link from 'next/link';
import { StatusBadge } from '@/components/dashboard/status-badge';
import { CardSkeleton } from '@/components/loading/skeleton';

export default function OrganizerDashboardPage() {
  // Fetch all events for KPIs
  const { data: eventsData, isLoading: eventsLoading } = useOrganizerEvents({ page: 1, pageSize: 100 });
  
  // Fetch recent bookings (we'll need to aggregate from all events)
  // For now, we'll use a placeholder approach
  const events = eventsData?.data || [];
  
  // Calculate KPIs
  const totalEvents = eventsData?.pagination?.totalCount || 0;
  const upcomingEvents = events.filter((e: EventListItem) => 
    e.status === EventStatus.Published || e.status === EventStatus.Approved
  ).length;
  
  // Calculate total bookings and revenue (simplified - would need proper aggregation)
  const totalBookings = events.reduce((sum: number, e: EventListItem) => {
    // This is a placeholder - in production, would fetch actual booking counts
    return sum + (e.maximumAttendees - e.availableSpots);
  }, 0);
  
  const totalRevenue = events.reduce((sum: number, e: EventListItem) => {
    // Placeholder calculation
    const bookings = e.maximumAttendees - e.availableSpots;
    return sum + (bookings * e.price);
  }, 0);

  const recentEvents = events.slice(0, 5);

  return (
    <AuthGuard>
      <PermissionGuard permission="events.read.own">
        <BaseLayout>
          <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
            <div className="mb-8">
              <h1 className="text-3xl font-bold text-gray-900">Organizer Dashboard</h1>
              <p className="mt-2 text-gray-600">Manage your events and track performance</p>
            </div>

            {/* KPI Cards */}
            <div className="grid grid-cols-1 md:grid-cols-3 gap-6 mb-8">
              <KPICard
                title="Total Events"
                value={totalEvents}
                loading={eventsLoading}
                icon={
                  <svg className="h-8 w-8" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                    <path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M8 7V3m8 4V3m-9 8h10M5 21h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v12a2 2 0 002 2z" />
                  </svg>
                }
              />
              <KPICard
                title="Total Bookings"
                value={totalBookings}
                loading={eventsLoading}
                subtitle={`Across ${totalEvents} events`}
                icon={
                  <svg className="h-8 w-8" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                    <path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M17 20h5v-2a3 3 0 00-5.356-1.857M17 20H7m10 0v-2c0-.656-.126-1.283-.356-1.857M7 20H2v-2a3 3 0 015.356-1.857M7 20v-2c0-.656.126-1.283.356-1.857m0 0a5.002 5.002 0 019.288 0M15 7a3 3 0 11-6 0 3 3 0 016 0zm6 3a2 2 0 11-4 0 2 2 0 014 0zM7 10a2 2 0 11-4 0 2 2 0 014 0z" />
                  </svg>
                }
              />
              <KPICard
                title="Total Revenue"
                value={`$${totalRevenue.toFixed(2)}`}
                loading={eventsLoading}
                icon={
                  <svg className="h-8 w-8" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                    <path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M12 8c-1.657 0-3 .895-3 2s1.343 2 3 2 3 .895 3 2-1.343 2-3 2m0-8c1.11 0 2.08.402 2.599 1M12 8V7m0 1v8m0 0v1m0-1c-1.11 0-2.08-.402-2.599-1M21 12a9 9 0 11-18 0 9 9 0 0118 0z" />
                  </svg>
                }
              />
            </div>

            {/* Recent Events */}
            <div className="bg-white rounded-lg shadow">
              <div className="px-6 py-4 border-b border-gray-200 flex justify-between items-center">
                <h2 className="text-lg font-semibold text-gray-900">Recent Events</h2>
                <Link
                  href="/organizer/events"
                  className="text-sm text-blue-600 hover:text-blue-800"
                >
                  View all →
                </Link>
              </div>

              {eventsLoading ? (
                <div className="p-6">
                  <CardSkeleton count={3} />
                </div>
              ) : recentEvents.length === 0 ? (
                <div className="p-12 text-center">
                  <p className="text-gray-500">No events yet.</p>
                  <Link
                    href="/organizer/events/create"
                    className="mt-4 inline-block text-sm text-blue-600 hover:text-blue-800"
                  >
                    Create Your First Event →
                  </Link>
                </div>
              ) : (
                <div className="divide-y divide-gray-200">
                  {recentEvents.map((event: EventListItem) => (
                    <Link
                      key={event.id}
                      href={`/organizer/events/${event.id}/edit`}
                      className="block px-6 py-4 hover:bg-gray-50 transition-colors"
                    >
                      <div className="flex items-center justify-between">
                        <div className="flex-1">
                          <div className="flex items-center gap-3 mb-2">
                            <StatusBadge status={event.status} type="event" />
                            <span className="text-sm font-medium text-gray-900">{event.title}</span>
                          </div>
                          <div className="text-sm text-gray-600">
                            {format(new Date(event.schedule.startDateTime), 'MMM d, yyyy')} • {event.location.city || 'Online'}
                          </div>
                          <div className="mt-1 text-xs text-gray-500">
                            {event.availableSpots} spots available • ${event.price.toFixed(2)} per ticket
                          </div>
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
      </PermissionGuard>
    </AuthGuard>
  );
}

