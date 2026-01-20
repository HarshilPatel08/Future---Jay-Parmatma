'use client';

import { useState } from 'react';
import { useRouter, useSearchParams } from 'next/navigation';
import { AuthGuard } from '@/components/guards/auth-guard';
import { PermissionGuard } from '@/components/guards/permission-guard';
import { BaseLayout } from '@/components/layouts/base-layout';
import { FilterTabs } from '@/components/dashboard/filter-tabs';
import { StatusBadge } from '@/components/dashboard/status-badge';
import { Pagination } from '@/components/events/pagination';
import { useAdminPayments } from '@/hooks/admin/use-admin-payments';
import { PaymentStatus, PaymentProvider } from '@/types/payments';
import { format } from 'date-fns';
import Link from 'next/link';
import { CardSkeleton } from '@/components/loading/skeleton';

export default function AdminPaymentsPage() {
  const router = useRouter();
  const searchParams = useSearchParams();
  const [page, setPage] = useState(Number(searchParams.get('page')) || 1);
  const [statusFilter, setStatusFilter] = useState<PaymentStatus | undefined>(
    searchParams.get('status') ? Number(searchParams.get('status')) : undefined
  );
  const [providerFilter, setProviderFilter] = useState<PaymentProvider | undefined>(
    searchParams.get('provider') ? Number(searchParams.get('provider')) : undefined
  );

  const { data, isLoading, error } = useAdminPayments({
    status: statusFilter,
    provider: providerFilter,
    page,
    pageSize: 20,
  });

  const payments = data?.data || [];
  const pagination = data?.pagination;

  const filterTabs = [
    { value: 'all', label: 'All', count: pagination?.totalCount },
    { value: PaymentStatus.Completed.toString(), label: 'Completed', count: undefined },
    { value: PaymentStatus.Failed.toString(), label: 'Failed', count: undefined },
    { value: PaymentStatus.Refunded.toString(), label: 'Refunded', count: undefined },
  ];

  const handleTabChange = (value: string) => {
    setStatusFilter(value === 'all' ? undefined : Number(value));
    setPage(1);
    router.push(`/admin/payments?status=${value === 'all' ? '' : value}&page=1`);
  };

  const handlePageChange = (newPage: number) => {
    setPage(newPage);
    router.push(`/admin/payments?status=${statusFilter || ''}&page=${newPage}`);
  };

  return (
    <AuthGuard>
      <PermissionGuard permission="payments.read.all">
        <BaseLayout>
          <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
            <div className="mb-8">
              <h1 className="text-3xl font-bold text-gray-900">All Payments</h1>
              <p className="mt-2 text-gray-600">Monitor payment transactions across the platform</p>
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
                      {(error as Error)?.message || 'Failed to load payments. Please try again.'}
                    </p>
                  </div>
                </div>
              ) : payments.length === 0 ? (
                <div className="p-12 text-center">
                  <p className="text-gray-500">No payments found.</p>
                </div>
              ) : (
                <>
                  <div className="divide-y divide-gray-200">
                    {payments.map((payment: any) => (
                      <div key={payment.id} className="px-6 py-4 hover:bg-gray-50 transition-colors">
                        <div className="flex items-center justify-between">
                          <div className="flex-1">
                            <div className="flex items-center gap-3 mb-2">
                              <StatusBadge status={payment.status} type="payment" />
                              <span className="text-sm font-medium text-gray-900">
                                Payment #{payment.id.substring(0, 8)}
                              </span>
                              {payment.provider && (
                                <span className="text-xs text-gray-500">({PaymentProvider[payment.provider]})</span>
                              )}
                            </div>
                            <div className="text-sm text-gray-600">
                              Booking: <Link href={`/dashboard/bookings/${payment.bookingId}`} className="text-blue-600 hover:text-blue-800">{payment.bookingId?.substring(0, 8) || 'Unknown'}</Link> •{' '}
                              User: <Link href={`/admin/users`} className="text-blue-600 hover:text-blue-800">{payment.userId?.substring(0, 8) || 'Unknown'}</Link>
                            </div>
                            <div className="mt-1 text-xs text-gray-500">
                              Amount: {payment.amount?.currency} ${payment.amount?.amount?.toFixed(2)}
                            </div>
                            {payment.createdAt && (
                              <div className="mt-1 text-xs text-gray-500">
                                Created {format(new Date(payment.createdAt), 'MMM d, yyyy')}
                              </div>
                            )}
                          </div>
                          <Link
                            href={`/dashboard/payments/${payment.id}`}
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

