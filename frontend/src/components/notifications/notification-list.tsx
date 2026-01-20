'use client';

import { Notification } from '@/types/notifications';
import { NotificationItem } from './notification-item';
import { EmptyState } from '../dashboard/empty-state';

interface NotificationListProps {
  notifications: Notification[];
  isLoading?: boolean;
  onNotificationClick?: (notification: Notification) => void;
}

export function NotificationList({ notifications, isLoading, onNotificationClick }: NotificationListProps) {
  if (isLoading) {
    return (
      <div className="divide-y divide-gray-200">
        {Array.from({ length: 5 }).map((_, i) => (
          <div key={i} className="p-4 animate-pulse">
            <div className="h-4 bg-gray-200 rounded w-3/4 mb-2"></div>
            <div className="h-3 bg-gray-200 rounded w-1/2"></div>
          </div>
        ))}
      </div>
    );
  }

  if (notifications.length === 0) {
    return (
      <EmptyState
        title="No notifications"
        description="You're all caught up! No new notifications."
      />
    );
  }

  return (
    <div className="divide-y divide-gray-200">
      {notifications.map((notification) => (
        <NotificationItem
          key={notification.id}
          notification={notification}
          onClick={() => onNotificationClick?.(notification)}
        />
      ))}
    </div>
  );
}


