'use client';

import { Notification, NotificationType } from '@/types/notifications';
import { format } from 'date-fns';
import Link from 'next/link';
import { useMarkNotificationRead } from '@/hooks/notifications/use-mark-notification-read';
import { formatDistanceToNow } from 'date-fns';

interface NotificationItemProps {
  notification: Notification;
  onClick?: () => void;
}

function getNotificationLink(notification: Notification): string | null {
  if (!notification.relatedEntityType || !notification.relatedEntityId) {
    return null;
  }

  switch (notification.relatedEntityType) {
    case 'Booking':
      return `/dashboard/bookings/${notification.relatedEntityId}`;
    case 'Payment':
      return `/dashboard/payments/${notification.relatedEntityId}`;
    case 'Event':
      return `/events/${notification.relatedEntityId}`;
    default:
      return null;
  }
}

export function NotificationItem({ notification, onClick }: NotificationItemProps) {
  const markReadMutation = useMarkNotificationRead();
  const link = getNotificationLink(notification);

  const handleClick = () => {
    if (!notification.isRead) {
      markReadMutation.mutate(notification.id);
    }
    if (onClick) {
      onClick();
    }
  };

  const timeAgo = formatDistanceToNow(new Date(notification.createdAt), { addSuffix: true });

  return (
    <div
      className={`p-4 border-b border-gray-200 hover:bg-gray-50 transition-colors cursor-pointer ${
        !notification.isRead ? 'bg-blue-50' : ''
      }`}
      onClick={handleClick}
    >
      {link ? (
        <Link href={link} className="block">
          <NotificationContent notification={notification} timeAgo={timeAgo} />
        </Link>
      ) : (
        <NotificationContent notification={notification} timeAgo={timeAgo} />
      )}
    </div>
  );
}

function NotificationContent({ notification, timeAgo }: { notification: Notification; timeAgo: string }) {
  return (
    <>
      <div className="flex items-start justify-between">
        <div className="flex-1">
          <div className="flex items-center gap-2 mb-1">
            <h4 className={`text-sm font-medium ${notification.isRead ? 'text-gray-900' : 'text-gray-900 font-semibold'}`}>
              {notification.title}
            </h4>
            {!notification.isRead && (
              <span className="w-2 h-2 bg-blue-600 rounded-full" aria-label="Unread" />
            )}
          </div>
          <p className="text-sm text-gray-600 line-clamp-2">{notification.message}</p>
          <div className="flex items-center gap-2 mt-2">
            <span className="text-xs text-gray-500">{timeAgo}</span>
            {notification.type === NotificationType.Email && (
              <span className="text-xs text-gray-500">• Email</span>
            )}
            {notification.type === NotificationType.InApp && (
              <span className="text-xs text-gray-500">• In-App</span>
            )}
          </div>
        </div>
      </div>
    </>
  );
}


