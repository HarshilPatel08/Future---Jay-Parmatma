'use client';

import { useState } from 'react';
import { useRouter, useSearchParams } from 'next/navigation';
import { AuthGuard } from '@/components/guards/auth-guard';
import { PermissionGuard } from '@/components/guards/permission-guard';
import { BaseLayout } from '@/components/layouts/base-layout';
import { FilterTabs } from '@/components/dashboard/filter-tabs';
import { StatusBadge } from '@/components/dashboard/status-badge';
import { Pagination } from '@/components/events/pagination';
import { useAdminBookings } from '@/hooks/admin/use-admin-bookings';
import { BookingStatus } from '@/types/bookings';
import { format } from 'date-fns';
import Link from 'next/link';
import { CardSkeleton } from '@/components/loading/skeleton';

export default function AdminBookingsPage() {
  const router = useRouter();
  const searchParams = useSearchParams();
  const [page, setPage] = useState(Number(searchParams.get('page')) || 1);
  const [statusFilter, setStatusFilter] = useState<BookingStatus | undefined>(
    searchParams.get('status') ? Number(searchParams.get('status')) : undefined
  );

  const { data, isLoading, error } = useAdminBookings({
    status: statusFilter,
    page,
    pageSize: 20,
  });

  const bookings = data?.data || [];
  const pagination = data?.pagination;

  const filterTabs = [
    { value: 'all', label: 'All', count: pagination?.totalCount },
    { value: BookingStatus.Reserved.toString(), label: 'Reserved', count: undefined },
    { value: BookingStatus.Confirmed.toString(), label: 'Confirmed', count: undefined },
    { value: BookingStatus.Cancelled.toString(), label: 'Cancelled', count: undefined },
  ];

  const handleTabChange = (value: string) => {
    setStatusFilter(value === 'all' ? undefined : Number(value));
    setPage(1);
    router.push(`/admin/bookings?status=${value === 'all' ? '' : value}&page=1`);
  };

  const handlePageChange = (newPage: number) => {
    setPage(newPage);
    router.push(`/admin/bookings?status=${statusFilter || ''}&page=${newPage}`);
  };

  return (
    <AuthGuard>
      <PermissionGuard permission="bookings.read.all">
        <BaseLayout>
          <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
            <div className="mb-8">
              <h1 className="text-3xl font-bold text-gray-900">All Bookings</h1>
              <p className="mt-2 text-gray-600">View and manage all bookings across the platform</p>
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
                      {(error as Error)?.message || 'Failed to load bookings. Please try again.'}
                    </p>
                  </div>
                </div>
              ) : bookings.length === 0 ? (
                <div className="p-12 text-center">
                  <p className="text-gray-500">No bookings found.</p>
                </div>
              ) : (
                <>
                  <div className="divide-y divide-gray-200">
                    {bookings.map((booking: any) => (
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
                              Event: <Link href={`/events/${booking.eventId}`} className="text-blue-600 hover:text-blue-800">{booking.eventId?.substring(0, 8) || 'Unknown'}</Link> •{' '}
                              User: <Link href={`/admin/users`} className="text-blue-600 hover:text-blue-800">{booking.userId?.substring(0, 8) || 'Unknown'}</Link>
                            </div>
                            <div className="mt-1 text-xs text-gray-500">
                              {booking.items?.length || 0} {booking.items?.length === 1 ? 'seat' : 'seats'} •{' '}
                              {booking.totalAmount?.currency} ${booking.totalAmount?.amount?.toFixed(2)}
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


