'use client';

import { useState } from 'react';
import { useRouter, useSearchParams } from 'next/navigation';
import { AuthGuard } from '@/components/guards/auth-guard';
import { PermissionGuard } from '@/components/guards/permission-guard';
import { BaseLayout } from '@/components/layouts/base-layout';
import { StatusBadge } from '@/components/dashboard/status-badge';
import { EmptyState } from '@/components/dashboard/empty-state';
import { Pagination } from '@/components/events/pagination';
import { usePendingEvents } from '@/hooks/admin/use-pending-events';
import { EventStatus } from '@/types/events';
import { format } from 'date-fns';
import Link from 'next/link';
import { CardSkeleton } from '@/components/loading/skeleton';

export default function AdminPendingEventsPage() {
  const router = useRouter();
  const searchParams = useSearchParams();
  const [page, setPage] = useState(Number(searchParams.get('page')) || 1);

  const { data, isLoading, error } = usePendingEvents({
    page,
    pageSize: 20,
  });

  const events = data?.data || [];
  const pagination = data?.pagination;

  const handlePageChange = (newPage: number) => {
    setPage(newPage);
    router.push(`/admin/events/pending?page=${newPage}`);
  };

  return (
    <AuthGuard>
      <PermissionGuard permission="events.approve">
        <BaseLayout>
          <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
            <div className="mb-8">
              <h1 className="text-3xl font-bold text-gray-900">Pending Event Approvals</h1>
              <p className="mt-2 text-gray-600">Review and approve events submitted by organizers</p>
            </div>

            <div className="bg-white rounded-lg shadow">
              {isLoading ? (
                <div className="p-6">
                  <CardSkeleton count={5} />
                </div>
              ) : error ? (
                <div className="p-6">
                  <div className="bg-red-50 border border-red-200 rounded-md p-4">
                    <p className="text-sm text-red-800">
                      {(error as Error)?.message || 'Failed to load pending events. Please try again.'}
                    </p>
                  </div>
                </div>
              ) : events.length === 0 ? (
                <EmptyState
                  title="No pending events"
                  description="All events have been reviewed. Great job!"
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
                                href={`/admin/events/${event.id}`}
                                className="text-sm font-medium text-gray-900 hover:text-blue-600"
                              >
                                {event.title}
                              </Link>
                            </div>
                            <div className="text-sm text-gray-600">
                              Organizer: {event.organizerId?.substring(0, 8) || 'Unknown'} •{' '}
                              {format(new Date(event.schedule.startDateTime), 'MMM d, yyyy')} •{' '}
                              {event.location.city || 'Online'}
                            </div>
                            <div className="mt-1 text-xs text-gray-500">
                              {event.availableSpots} spots available • ${event.price.toFixed(2)} per ticket
                            </div>
                            {event.description && (
                              <p className="mt-2 text-sm text-gray-600 line-clamp-2">{event.description}</p>
                            )}
                          </div>
                          <div className="flex items-center gap-2">
                            <Link
                              href={`/admin/events/${event.id}`}
                              className="text-sm text-blue-600 hover:text-blue-800"
                            >
                              Review →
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

