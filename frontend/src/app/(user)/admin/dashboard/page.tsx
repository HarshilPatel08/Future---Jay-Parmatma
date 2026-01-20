'use client';

import { AuthGuard } from '@/components/guards/auth-guard';
import { PermissionGuard } from '@/components/guards/permission-guard';
import { BaseLayout } from '@/components/layouts/base-layout';
import { KPICard } from '@/components/organizer/kpi-card';
import { usePendingEvents } from '@/hooks/admin/use-pending-events';
import { useAdminBookings } from '@/hooks/admin/use-admin-bookings';
import { useAdminPayments } from '@/hooks/admin/use-admin-payments';
import { useAdminUsers } from '@/hooks/admin/use-admin-users';
import Link from 'next/link';
import { CardSkeleton } from '@/components/loading/skeleton';

export default function AdminDashboardPage() {
  // Fetch data for KPIs
  const { data: pendingEventsData, isLoading: pendingLoading } = usePendingEvents({ page: 1, pageSize: 1 });
  const { data: bookingsData, isLoading: bookingsLoading } = useAdminBookings({ page: 1, pageSize: 1 });
  const { data: paymentsData, isLoading: paymentsLoading } = useAdminPayments({ page: 1, pageSize: 1 });
  const { data: usersData, isLoading: usersLoading } = useAdminUsers({ page: 1, pageSize: 1 });

  const pendingCount = pendingEventsData?.pagination?.totalCount || 0;
  const totalBookings = bookingsData?.pagination?.totalCount || 0;
  const totalPayments = paymentsData?.pagination?.totalCount || 0;
  const totalUsers = usersData?.pagination?.totalCount || 0;

  // Calculate revenue (placeholder - would need proper aggregation)
  const totalRevenue = 0; // TODO: Calculate from payments

  return (
    <AuthGuard>
      <PermissionGuard permission="events.approve">
        <BaseLayout>
          <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
            <div className="mb-8">
              <h1 className="text-3xl font-bold text-gray-900">Admin Dashboard</h1>
              <p className="mt-2 text-gray-600">Manage platform operations and moderation</p>
            </div>

            {/* KPI Cards */}
            <div className="grid grid-cols-1 md:grid-cols-4 gap-6 mb-8">
              <KPICard
                title="Pending Approvals"
                value={pendingCount}
                loading={pendingLoading}
                icon={
                  <svg className="h-8 w-8" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                    <path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M9 12l2 2 4-4m6 2a9 9 0 11-18 0 9 9 0 0118 0z" />
                  </svg>
                }
              />
              <KPICard
                title="Total Users"
                value={totalUsers}
                loading={usersLoading}
                icon={
                  <svg className="h-8 w-8" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                    <path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M12 4.354a4 4 0 110 5.292M15 21H3v-1a6 6 0 0112 0v1zm0 0h6v-1a6 6 0 00-9-5.197M13 7a4 4 0 11-8 0 4 4 0 018 0z" />
                  </svg>
                }
              />
              <KPICard
                title="Total Bookings"
                value={totalBookings}
                loading={bookingsLoading}
                icon={
                  <svg className="h-8 w-8" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                    <path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M17 20h5v-2a3 3 0 00-5.356-1.857M17 20H7m10 0v-2c0-.656-.126-1.283-.356-1.857M7 20H2v-2a3 3 0 015.356-1.857M7 20v-2c0-.656.126-1.283.356-1.857m0 0a5.002 5.002 0 019.288 0M15 7a3 3 0 11-6 0 3 3 0 016 0zm6 3a2 2 0 11-4 0 2 2 0 014 0zM7 10a2 2 0 11-4 0 2 2 0 014 0z" />
                  </svg>
                }
              />
              <KPICard
                title="Total Revenue"
                value={`$${totalRevenue.toFixed(2)}`}
                loading={paymentsLoading}
                icon={
                  <svg className="h-8 w-8" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                    <path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M12 8c-1.657 0-3 .895-3 2s1.343 2 3 2 3 .895 3 2-1.343 2-3 2m0-8c1.11 0 2.08.402 2.599 1M12 8V7m0 1v8m0 0v1m0-1c-1.11 0-2.08-.402-2.599-1M21 12a9 9 0 11-18 0 9 9 0 0118 0z" />
                  </svg>
                }
              />
            </div>

            {/* Quick Actions */}
            <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-4 mb-8">
              <Link
                href="/admin/events/pending"
                className="bg-white rounded-lg shadow p-6 hover:shadow-lg transition-shadow"
              >
                <div className="flex items-center justify-between">
                  <div>
                    <h3 className="text-lg font-semibold text-gray-900">Pending Events</h3>
                    <p className="text-sm text-gray-600 mt-1">Review and approve events</p>
                  </div>
                  {pendingCount > 0 && (
                    <span className="bg-red-100 text-red-800 text-xs font-medium px-2.5 py-0.5 rounded-full">
                      {pendingCount}
                    </span>
                  )}
                </div>
              </Link>

              <Link
                href="/admin/bookings"
                className="bg-white rounded-lg shadow p-6 hover:shadow-lg transition-shadow"
              >
                <div>
                  <h3 className="text-lg font-semibold text-gray-900">All Bookings</h3>
                  <p className="text-sm text-gray-600 mt-1">View and manage bookings</p>
                </div>
              </Link>

              <Link
                href="/admin/payments"
                className="bg-white rounded-lg shadow p-6 hover:shadow-lg transition-shadow"
              >
                <div>
                  <h3 className="text-lg font-semibold text-gray-900">All Payments</h3>
                  <p className="text-sm text-gray-600 mt-1">Monitor payment transactions</p>
                </div>
              </Link>

              <Link
                href="/admin/users"
                className="bg-white rounded-lg shadow p-6 hover:shadow-lg transition-shadow"
              >
                <div>
                  <h3 className="text-lg font-semibold text-gray-900">User Management</h3>
                  <p className="text-sm text-gray-600 mt-1">Manage user accounts</p>
                </div>
              </Link>
            </div>
          </div>
        </BaseLayout>
      </PermissionGuard>
    </AuthGuard>
  );
}


