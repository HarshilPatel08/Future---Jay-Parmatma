'use client';

import { BookingStatus } from '@/types/bookings';
import { PaymentStatus } from '@/types/payments';
import { EventStatus } from '@/types/events';

interface StatusBadgeProps {
  status: BookingStatus | PaymentStatus | EventStatus;
  type: 'booking' | 'payment' | 'event';
}

const bookingStatusConfig: Record<BookingStatus, { label: string; className: string }> = {
  [BookingStatus.Draft]: { label: 'Draft', className: 'bg-gray-100 text-gray-800' },
  [BookingStatus.Reserved]: { label: 'Reserved', className: 'bg-yellow-100 text-yellow-800' },
  [BookingStatus.Confirmed]: { label: 'Confirmed', className: 'bg-green-100 text-green-800' },
  [BookingStatus.Cancelled]: { label: 'Cancelled', className: 'bg-red-100 text-red-800' },
};

const paymentStatusConfig: Record<PaymentStatus, { label: string; className: string }> = {
  [PaymentStatus.Pending]: { label: 'Pending', className: 'bg-yellow-100 text-yellow-800' },
  [PaymentStatus.Completed]: { label: 'Completed', className: 'bg-green-100 text-green-800' },
  [PaymentStatus.Failed]: { label: 'Failed', className: 'bg-red-100 text-red-800' },
  [PaymentStatus.Cancelled]: { label: 'Cancelled', className: 'bg-gray-100 text-gray-800' },
  [PaymentStatus.Refunded]: { label: 'Refunded', className: 'bg-blue-100 text-blue-800' },
};

const eventStatusConfig: Record<EventStatus, { label: string; className: string }> = {
  [EventStatus.Draft]: { label: 'Draft', className: 'bg-gray-100 text-gray-800' },
  [EventStatus.PendingApproval]: { label: 'Pending Approval', className: 'bg-yellow-100 text-yellow-800' },
  [EventStatus.Approved]: { label: 'Approved', className: 'bg-blue-100 text-blue-800' },
  [EventStatus.Published]: { label: 'Published', className: 'bg-green-100 text-green-800' },
  [EventStatus.Completed]: { label: 'Completed', className: 'bg-purple-100 text-purple-800' },
  [EventStatus.Cancelled]: { label: 'Cancelled', className: 'bg-red-100 text-red-800' },
};

export function StatusBadge({ status, type }: StatusBadgeProps) {
  let config;
  if (type === 'booking') {
    config = bookingStatusConfig[status as BookingStatus];
  } else if (type === 'payment') {
    config = paymentStatusConfig[status as PaymentStatus];
  } else if (type === 'event') {
    config = eventStatusConfig[status as EventStatus];
  }

  if (!config) {
    return null;
  }

  return (
    <span className={`inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium ${config.className}`}>
      {config.label}
    </span>
  );
}
