'use client';

import { useState } from 'react';
import { useRouter, useSearchParams } from 'next/navigation';
import { AuthGuard } from '@/components/guards/auth-guard';
import { PermissionGuard } from '@/components/guards/permission-guard';
import { BaseLayout } from '@/components/layouts/base-layout';
import { FilterTabs } from '@/components/dashboard/filter-tabs';
import { NotificationList } from '@/components/notifications/notification-list';
import { Pagination } from '@/components/events/pagination';
import { useUserNotifications } from '@/hooks/notifications/use-user-notifications';
import { NotificationType } from '@/types/notifications';
import { CardSkeleton } from '@/components/loading/skeleton';

export default function NotificationsPage() {
  const router = useRouter();
  const searchParams = useSearchParams();
  const [page, setPage] = useState(Number(searchParams.get('page')) || 1);
  const [typeFilter, setTypeFilter] = useState<NotificationType | undefined>(
    searchParams.get('type') ? Number(searchParams.get('type')) : undefined
  );
  const [isReadFilter, setIsReadFilter] = useState<boolean | undefined>(
    searchParams.get('isRead') === 'true' ? true : searchParams.get('isRead') === 'false' ? false : undefined
  );

  const { data, isLoading, error } = useUserNotifications({
    type: typeFilter,
    isRead: isReadFilter,
    page,
    pageSize: 20,
  });

  const notifications = data?.data || [];
  const pagination = data?.pagination;

  const filterTabs = [
    { value: 'all', label: 'All', count: pagination?.totalCount },
    { value: 'unread', label: 'Unread', count: undefined },
    { value: NotificationType.InApp.toString(), label: 'In-App', count: undefined },
    { value: NotificationType.Email.toString(), label: 'Email', count: undefined },
  ];

  const handleTabChange = (value: string) => {
    if (value === 'all') {
      setTypeFilter(undefined);
      setIsReadFilter(undefined);
    } else if (value === 'unread') {
      setTypeFilter(undefined);
      setIsReadFilter(false);
    } else {
      setTypeFilter(Number(value));
      setIsReadFilter(undefined);
    }
    setPage(1);
    router.push(`/notifications?type=${value === 'all' || value === 'unread' ? '' : value}&isRead=${value === 'unread' ? 'false' : ''}&page=1`);
  };

  const handlePageChange = (newPage: number) => {
    setPage(newPage);
    const typeParam = typeFilter !== undefined ? typeFilter.toString() : '';
    const isReadParam = isReadFilter !== undefined ? isReadFilter.toString() : '';
    router.push(`/notifications?type=${typeParam}&isRead=${isReadParam}&page=${newPage}`);
  };

  return (
    <AuthGuard>
      <PermissionGuard permission="notifications.read.own">
        <BaseLayout>
          <div className="max-w-4xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
            <div className="mb-8">
              <h1 className="text-3xl font-bold text-gray-900">Notifications</h1>
              <p className="mt-2 text-gray-600">Manage your notifications and stay updated</p>
            </div>

            <div className="bg-white rounded-lg shadow">
              <FilterTabs
                tabs={filterTabs}
                activeTab={
                  isReadFilter === false
                    ? 'unread'
                    : typeFilter !== undefined
                    ? typeFilter.toString()
                    : 'all'
                }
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
                      {(error as Error)?.message || 'Failed to load notifications. Please try again.'}
                    </p>
                  </div>
                </div>
              ) : (
                <>
                  <NotificationList notifications={notifications} />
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


