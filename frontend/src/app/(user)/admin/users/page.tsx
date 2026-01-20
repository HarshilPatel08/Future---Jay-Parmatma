'use client';

import { useState } from 'react';
import { useRouter, useSearchParams } from 'next/navigation';
import { AuthGuard } from '@/components/guards/auth-guard';
import { PermissionGuard } from '@/components/guards/permission-guard';
import { BaseLayout } from '@/components/layouts/base-layout';
import { Pagination } from '@/components/events/pagination';
import { useAdminUsers } from '@/hooks/admin/use-admin-users';
import { useBlockUser } from '@/hooks/admin/use-block-user';
import { useUnblockUser } from '@/hooks/admin/use-unblock-user';
import { ConfirmationDialog } from '@/components/admin/confirmation-dialog';
import { format } from 'date-fns';
import { CardSkeleton } from '@/components/loading/skeleton';

export default function AdminUsersPage() {
  const router = useRouter();
  const searchParams = useSearchParams();
  const [page, setPage] = useState(Number(searchParams.get('page')) || 1);
  const [blockingUserId, setBlockingUserId] = useState<string | null>(null);
  const [showBlockDialog, setShowBlockDialog] = useState(false);
  const [blockReason, setBlockReason] = useState('');

  const { data, isLoading, error } = useAdminUsers({
    page,
    pageSize: 20,
  });

  const users = data?.data || [];
  const pagination = data?.pagination;

  const blockUserMutation = useBlockUser(blockingUserId || '');
  const unblockUserMutation = useUnblockUser(blockingUserId || '');

  const handlePageChange = (newPage: number) => {
    setPage(newPage);
    router.push(`/admin/users?page=${newPage}`);
  };

  const handleBlockClick = (userId: string) => {
    setBlockingUserId(userId);
    setShowBlockDialog(true);
  };

  const handleBlockConfirm = () => {
    if (blockingUserId) {
      blockUserMutation.mutate(blockReason || undefined, {
        onSuccess: () => {
          setShowBlockDialog(false);
          setBlockingUserId(null);
          setBlockReason('');
        },
      });
    }
  };

  const handleUnblock = (userId: string) => {
    setBlockingUserId(userId);
    unblockUserMutation.mutate(undefined, {
      onSuccess: () => {
        setBlockingUserId(null);
      },
    });
  };

  return (
    <AuthGuard>
      <PermissionGuard permission="users.read">
        <BaseLayout>
          <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
            <div className="mb-8">
              <h1 className="text-3xl font-bold text-gray-900">User Management</h1>
              <p className="mt-2 text-gray-600">Manage user accounts and permissions</p>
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
                      {(error as Error)?.message || 'Failed to load users. Please try again.'}
                    </p>
                  </div>
                </div>
              ) : users.length === 0 ? (
                <div className="p-12 text-center">
                  <p className="text-gray-500">No users found.</p>
                </div>
              ) : (
                <>
                  <div className="divide-y divide-gray-200">
                    {users.map((user: any) => (
                      <div key={user.id} className="px-6 py-4 hover:bg-gray-50 transition-colors">
                        <div className="flex items-center justify-between">
                          <div className="flex-1">
                            <div className="flex items-center gap-3 mb-2">
                              <span className="text-sm font-medium text-gray-900">{user.email || user.id.substring(0, 8)}</span>
                              {user.isBlocked && (
                                <span className="px-2 py-1 text-xs font-medium bg-red-100 text-red-800 rounded-full">
                                  Blocked
                                </span>
                              )}
                              {user.roles && user.roles.length > 0 && (
                                <span className="px-2 py-1 text-xs font-medium bg-blue-100 text-blue-800 rounded-full">
                                  {user.roles.join(', ')}
                                </span>
                              )}
                            </div>
                            <div className="text-sm text-gray-600">
                              User ID: {user.id.substring(0, 8)}...
                            </div>
                            {user.createdAt && (
                              <div className="mt-1 text-xs text-gray-500">
                                Joined {format(new Date(user.createdAt), 'MMM d, yyyy')}
                              </div>
                            )}
                          </div>
                          <div className="flex items-center gap-2">
                            {user.isBlocked ? (
                              <button
                                onClick={() => handleUnblock(user.id)}
                                disabled={unblockUserMutation.isPending}
                                className="text-sm text-green-600 hover:text-green-800 disabled:opacity-50"
                              >
                                Unblock
                              </button>
                            ) : (
                              <button
                                onClick={() => handleBlockClick(user.id)}
                                className="text-sm text-red-600 hover:text-red-800"
                              >
                                Block
                              </button>
                            )}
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

            {/* Block User Dialog */}
            {showBlockDialog && (
              <div className="fixed inset-0 z-50 overflow-y-auto">
                <div className="flex min-h-full items-center justify-center p-4">
                  <div className="fixed inset-0 bg-black bg-opacity-25" onClick={() => setShowBlockDialog(false)} />
                  <div className="relative bg-white rounded-lg shadow-xl p-6 w-full max-w-md">
                    <h3 className="text-lg font-medium text-gray-900 mb-4">Block User</h3>
                    <p className="text-sm text-gray-600 mb-4">
                      Please provide a reason for blocking this user. They will be notified.
                    </p>
                    <textarea
                      value={blockReason}
                      onChange={(e) => setBlockReason(e.target.value)}
                      placeholder="Enter block reason..."
                      rows={4}
                      className="w-full px-3 py-2 border border-gray-300 rounded-md shadow-sm focus:outline-none focus:ring-blue-500 focus:border-blue-500 sm:text-sm"
                    />
                    <div className="mt-6 flex gap-3 justify-end">
                      <button
                        type="button"
                        onClick={() => {
                          setShowBlockDialog(false);
                          setBlockReason('');
                        }}
                        className="px-4 py-2 border border-gray-300 text-sm font-medium rounded-md text-gray-700 bg-white hover:bg-gray-50"
                        disabled={blockUserMutation.isPending}
                      >
                        Cancel
                      </button>
                      <button
                        type="button"
                        onClick={handleBlockConfirm}
                        disabled={blockUserMutation.isPending}
                        className="px-4 py-2 border border-transparent text-sm font-medium rounded-md text-white bg-red-600 hover:bg-red-700 disabled:opacity-50 disabled:cursor-not-allowed"
                      >
                        {blockUserMutation.isPending ? 'Blocking...' : 'Block User'}
                      </button>
                    </div>
                  </div>
                </div>
              </div>
            )}
          </div>
        </BaseLayout>
      </PermissionGuard>
    </AuthGuard>
  );
}


