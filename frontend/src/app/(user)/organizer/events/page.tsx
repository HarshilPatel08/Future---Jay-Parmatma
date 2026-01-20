'use client';

import { useState } from 'react';
import { useRouter, useSearchParams } from 'next/navigation';
import { AuthGuard } from '@/components/guards/auth-guard';
import { PermissionGuard } from '@/components/guards/permission-guard';
import { BaseLayout } from '@/components/layouts/base-layout';
import { FilterTabs } from '@/components/dashboard/filter-tabs';
import { StatusBadge } from '@/components/dashboard/status-badge';
import { EmptyState } from '@/components/dashboard/empty-state';
import { Pagination } from '@/components/events/pagination';
import { useOrganizerEvents } from '@/hooks/organizer/use-organizer-events';
import { EventStatus } from '@/types/events';
import { format } from 'date-fns';
import Link from 'next/link';
import { CardSkeleton } from '@/components/loading/skeleton';

export default function OrganizerEventsPage() {
  const router = useRouter();
  const searchParams = useSearchParams();
  const [page, setPage] = useState(Number(searchParams.get('page')) || 1);
  const [statusFilter, setStatusFilter] = useState<EventStatus | undefined>(
    searchParams.get('status') ? Number(searchParams.get('status')) : undefined
  );

  const { data, isLoading, error } = useOrganizerEvents({
    status: statusFilter,
    page,
    pageSize: 20,
  });

  const events = data?.data || [];
  const pagination = data?.pagination;

  const filterTabs = [
    { value: 'all', label: 'All', count: pagination?.totalCount },
    { value: EventStatus.Draft.toString(), label: 'Draft', count: undefined },
    { value: EventStatus.PendingApproval.toString(), label: 'Pending Approval', count: undefined },
    { value: EventStatus.Approved.toString(), label: 'Approved', count: undefined },
  ];

  const handleTabChange = (value: string) => {
    setStatusFilter(value === 'all' ? undefined : Number(value));
    setPage(1);
    router.push(`/organizer/events?status=${value === 'all' ? '' : value}&page=1`);
  };

  const handlePageChange = (newPage: number) => {
    setPage(newPage);
    router.push(`/organizer/events?status=${statusFilter || ''}&page=${newPage}`);
  };

  return (
    <AuthGuard>
      <PermissionGuard permission="events.read.own">
        <BaseLayout>
          <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
            <div className="mb-8 flex justify-between items-center">
              <div>
                <h1 className="text-3xl font-bold text-gray-900">My Events</h1>
                <p className="mt-2 text-gray-600">Manage your events</p>
              </div>
              <Link
                href="/organizer/events/create"
                className="inline-flex items-center px-4 py-2 border border-transparent text-sm font-medium rounded-md text-white bg-blue-600 hover:bg-blue-700 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-blue-500"
              >
                Create Event
              </Link>
            </div>

            <div className="bg-white rounded-lg shadow">
              <FilterTabs
                tabs={filterTabs}
                activeTab={statusFilter?.toString() || 'all'}
                onTabChange={handleTabChange}
              />

              {isLoading ? (
                <div className="p-6">
                  <CardSkeleton count={5} />
                </div>
              ) : error ? (
                <div className="p-6">
                  <div className="bg-red-50 border border-red-200 rounded-md p-4">
                    <p className="text-sm text-red-800">
                      {(error as Error)?.message || 'Failed to load events. Please try again.'}
                    </p>
                  </div>
                </div>
              ) : events.length === 0 ? (
                <EmptyState
                  title="No events found"
                  description={
                    statusFilter !== undefined
                      ? `You don't have any ${EventStatus[statusFilter]?.toLowerCase() || 'events with this status'}.`
                      : "You haven't created any events yet."
                  }
                  action={
                    statusFilter === undefined
                      ? {
                          label: 'Create Event',
                          onClick: () => router.push('/organizer/events/create'),
                        }
                      : undefined
                  }
                />
              ) : (
                <>
                  <div className="divide-y divide-gray-200">
                    {events.map((event: any) => (
                      <div key={event.id} className="px-6 py-4 hover:bg-gray-50 transition-colors">
                        <div className="flex items-center justify-between">
                          <div className="flex-1">
                            <div className="flex items-center gap-3 mb-2">
                              <StatusBadge status={event.status} type="event" />
                              <Link
                                href={`/organizer/events/${event.id}/edit`}
                                className="text-sm font-medium text-gray-900 hover:text-blue-600"
                              >
                                {event.title}
                              </Link>
                            </div>
                            <div className="text-sm text-gray-600">
                              {format(new Date(event.schedule.startDateTime), 'MMM d, yyyy')} • {event.location.city || 'Online'}
                            </div>
                            <div className="mt-1 text-xs text-gray-500">
                              {event.availableSpots} spots available • ${event.price.toFixed(2)} per ticket
                            </div>
                          </div>
                          <div className="flex items-center gap-2">
                            <Link
                              href={`/organizer/events/${event.id}/bookings`}
                              className="text-sm text-blue-600 hover:text-blue-800"
                            >
                              View Bookings
                            </Link>
                            <Link
                              href={`/organizer/events/${event.id}/edit`}
                              className="text-sm text-gray-600 hover:text-gray-900"
                            >
                              Edit
                            </Link>
                          </div>
                        </div>
                      </div>
                    ))}
                  </div>

                  {pagination && pagination.totalPages > 1 && (
                    <div className="px-6 py-4 border-t border-gray-200">
                      <Pagination pagination={pagination} onPageChange={handlePageChange} />
                    </div>
                  )}
                </>
              )}
            </div>
          </div>
        </BaseLayout>
      </PermissionGuard>
    </AuthGuard>
  );
}

