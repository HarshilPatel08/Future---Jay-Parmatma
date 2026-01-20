'use client';

import { Notification } from '@/types/notifications';
import { NotificationList } from './notification-list';
import Link from 'next/link';

interface NotificationDropdownProps {
  notifications: Notification[];
  isLoading?: boolean;
  unreadCount: number;
  onClose: () => void;
}

export function NotificationDropdown({
  notifications,
  isLoading,
  unreadCount,
  onClose,
}: NotificationDropdownProps) {
  return (
    <div className="absolute right-0 mt-2 w-80 bg-white rounded-lg shadow-lg ring-1 ring-black ring-opacity-5 z-50">
      <div className="p-4 border-b border-gray-200 flex items-center justify-between">
        <h3 className="text-lg font-semibold text-gray-900">Notifications</h3>
        {unreadCount > 0 && (
          <span className="px-2 py-1 text-xs font-medium text-white bg-blue-600 rounded-full">
            {unreadCount} new
          </span>
        )}
      </div>

      <div className="max-h-96 overflow-y-auto">
        <NotificationList notifications={notifications} isLoading={isLoading} />
      </div>

      <div className="p-4 border-t border-gray-200">
        <Link
          href="/notifications"
          onClick={onClose}
          className="block text-center text-sm font-medium text-blue-600 hover:text-blue-800"
        >
          View all notifications →
        </Link>
      </div>
    </div>
  );
}


