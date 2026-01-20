'use client';

import { use, useState } from 'react';
import { useRouter, useSearchParams } from 'next/navigation';
import { AuthGuard } from '@/components/guards/auth-guard';
import { PermissionGuard } from '@/components/guards/permission-guard';
import { BaseLayout } from '@/components/layouts/base-layout';
import { FilterTabs } from '@/components/dashboard/filter-tabs';
import { StatusBadge } from '@/components/dashboard/status-badge';
import { Pagination } from '@/components/events/pagination';
import { useOrganizerEvent } from '@/hooks/organizer/use-organizer-event';
import { useEventBookings } from '@/hooks/organizer/use-event-bookings';
import { BookingStatus } from '@/types/bookings';
import { format } from 'date-fns';
import Link from 'next/link';
import { CardSkeleton } from '@/components/loading/skeleton';

interface EventBookingsPageProps {
  params: Promise<{ id: string }>;
}

export default function EventBookingsPage({ params }: EventBookingsPageProps) {
  const { id: eventId } = use(params);
  const router = useRouter();
  const searchParams = useSearchParams();
  const [page, setPage] = useState(Number(searchParams.get('page')) || 1);
  const [statusFilter, setStatusFilter] = useState<BookingStatus | undefined>(
    searchParams.get('status') ? Number(searchParams.get('status')) : undefined
  );

  const { data: event, isLoading: eventLoading } = useOrganizerEvent(eventId);
  const { data: bookingsData, isLoading: bookingsLoading } = useEventBookings({
    eventId,
    status: statusFilter,
    page,
    pageSize: 20,
  });

  const bookings = bookingsData?.data || [];
  const pagination = bookingsData?.pagination;

  const filterTabs = [
    { value: 'all', label: 'All', count: pagination?.totalCount },
    { value: BookingStatus.Reserved.toString(), label: 'Reserved', count: undefined },
    { value: BookingStatus.Confirmed.toString(), label: 'Confirmed', count: undefined },
    { value: BookingStatus.Cancelled.toString(), label: 'Cancelled', count: undefined },
  ];

  const handleTabChange = (value: string) => {
    setStatusFilter(value === 'all' ? undefined : Number(value));
    setPage(1);
    router.push(`/organizer/events/${eventId}/bookings?status=${value === 'all' ? '' : value}&page=1`);
  };

  const handlePageChange = (newPage: number) => {
    setPage(newPage);
    router.push(`/organizer/events/${eventId}/bookings?status=${statusFilter || ''}&page=${newPage}`);
  };

  const handleExportCSV = () => {
    // TODO: Implement CSV export
    alert('CSV export functionality coming soon');
  };

  if (eventLoading) {
    return (
      <AuthGuard>
        <PermissionGuard permission="bookings.read.event">
          <BaseLayout>
            <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
              <CardSkeleton />
            </div>
          </BaseLayout>
        </PermissionGuard>
      </AuthGuard>
    );
  }

  return (
    <AuthGuard>
      <PermissionGuard permission="bookings.read.event">
        <BaseLayout>
          <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
            <Link
              href={`/organizer/events/${eventId}/edit`}
              className="text-sm text-blue-600 hover:text-blue-800 mb-4 inline-block"
            >
              ← Back to Event
            </Link>

            <div className="mb-8 flex justify-between items-center">
              <div>
                <h1 className="text-3xl font-bold text-gray-900">Event Bookings</h1>
                <p className="mt-2 text-gray-600">{event?.title}</p>
              </div>
              <button
                onClick={handleExportCSV}
                className="inline-flex items-center px-4 py-2 border border-gray-300 text-sm font-medium rounded-md text-gray-700 bg-white hover:bg-gray-50 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-blue-500"
              >
                Export CSV
              </button>
            </div>

            <div className="bg-white rounded-lg shadow">
              <FilterTabs
                tabs={filterTabs}
                activeTab={statusFilter?.toString() || 'all'}
                onTabChange={handleTabChange}
              />

              {bookingsLoading ? (
                <div className="p-6">
                  <CardSkeleton count={5} />
                </div>
              ) : bookings.length === 0 ? (
                <div className="p-12 text-center">
                  <p className="text-gray-500">No bookings found for this event.</p>
                </div>
              ) : (
                <>
                  <div className="divide-y divide-gray-200">
                    {bookings.map((booking: any) => {
                      const formatSeatLabel = (item: typeof booking.items[0]) => {
                        return item.section ? `${item.section}-${item.row}${item.seatNumber}` : `${item.row}${item.seatNumber}`;
                      };

                      return (
                        <div key={booking.id} className="px-6 py-4 hover:bg-gray-50 transition-colors">
                          <div className="flex items-center justify-between">
                            <div className="flex-1">
                              <div className="flex items-center gap-3 mb-2">
                                <StatusBadge status={booking.status} type="booking" />
                                <span className="text-sm font-medium text-gray-900">
                                  Booking #{booking.id.substring(0, 8)}
                                </span>
                              </div>
                              <div className="text-sm text-gray-600">
                                {booking.items?.length || 0} {booking.items?.length === 1 ? 'seat' : 'seats'} •{' '}
                                {booking.totalAmount?.currency} ${booking.totalAmount?.amount?.toFixed(2)}
                              </div>
                              <div className="mt-1 text-xs text-gray-500">
                                Seats: {booking.items?.map((item: any) => formatSeatLabel(item)).join(', ')}
                              </div>
                              {booking.createdAt && (
                                <div className="mt-1 text-xs text-gray-500">
                                  Created {format(new Date(booking.createdAt), 'MMM d, yyyy')}
                                </div>
                              )}
                            </div>
                            <Link
                              href={`/dashboard/bookings/${booking.id}`}
                              className="text-sm text-blue-600 hover:text-blue-800"
                            >
                              View Details →
                            </Link>
                          </div>
                        </div>
                      );
                    })}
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


