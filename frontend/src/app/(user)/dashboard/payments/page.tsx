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
import { useUserPayments } from '@/hooks/payments/use-user-payments';
import { PaymentStatus, PaymentProvider } from '@/types/payments';
import { format } from 'date-fns';
import Link from 'next/link';
import { CardSkeleton } from '@/components/loading/skeleton';

export default function PaymentsListPage() {
  const router = useRouter();
  const searchParams = useSearchParams();
  const [page, setPage] = useState(Number(searchParams.get('page')) || 1);
  const [statusFilter, setStatusFilter] = useState<PaymentStatus | undefined>(
    searchParams.get('status') ? Number(searchParams.get('status')) : undefined
  );

  const { data, isLoading, error } = useUserPayments({
    status: statusFilter,
    page,
    pageSize: 20,
  });

  const payments = data?.data || [];
  const pagination = data?.pagination;

  const filterTabs = [
    { value: 'all', label: 'All', count: pagination?.totalCount },
    { value: PaymentStatus.Pending.toString(), label: 'Pending', count: undefined },
    { value: PaymentStatus.Completed.toString(), label: 'Completed', count: undefined },
    { value: PaymentStatus.Failed.toString(), label: 'Failed', count: undefined },
    { value: PaymentStatus.Refunded.toString(), label: 'Refunded', count: undefined },
  ];

  const handleTabChange = (value: string) => {
    setStatusFilter(value === 'all' ? undefined : Number(value));
    setPage(1);
    router.push(`/dashboard/payments?status=${value === 'all' ? '' : value}&page=1`);
  };

  const handlePageChange = (newPage: number) => {
    setPage(newPage);
    router.push(`/dashboard/payments?status=${statusFilter || ''}&page=${newPage}`);
  };

  return (
    <AuthGuard>
      <PermissionGuard permission="payments.read.own">
        <BaseLayout>
          <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
            <div className="mb-8">
              <h1 className="text-3xl font-bold text-gray-900">My Payments</h1>
              <p className="mt-2 text-gray-600">View and manage your payment history</p>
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
                <EmptyState
                  title="No payments found"
                  description={
                    statusFilter
                      ? `You don't have any ${PaymentStatus[statusFilter].toLowerCase()} payments.`
                      : "You haven't made any payments yet."
                  }
                />
              ) : (
                <>
                  <div className="divide-y divide-gray-200">
                    {payments.map((payment: any) => (
                      <Link
                        key={payment.id}
                        href={`/dashboard/payments/${payment.id}`}
                        className="block px-6 py-4 hover:bg-gray-50 transition-colors"
                      >
                        <div className="flex items-center justify-between">
                          <div className="flex-1">
                            <div className="flex items-center gap-3 mb-2">
                              <StatusBadge status={payment.status} type="payment" />
                              <span className="text-sm font-medium text-gray-900">
                                Payment #{payment.id.substring(0, 8)}
                              </span>
                            </div>
                            <div className="text-sm text-gray-600">
                              {payment.amount?.currency} ${payment.amount?.amount?.toFixed(2)} •{' '}
                              {payment.provider ? PaymentProvider[payment.provider] : 'N/A'}
                            </div>
                            {payment.createdAt && (
                              <div className="mt-1 text-xs text-gray-500">
                                {format(new Date(payment.createdAt), 'MMM d, yyyy')}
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

