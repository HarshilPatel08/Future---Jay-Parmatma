'use client';

import { Booking } from '@/types/bookings';
import { format } from 'date-fns';

interface PaymentSummaryProps {
  booking: Booking;
}

export function PaymentSummary({ booking }: PaymentSummaryProps) {
  const formatSeatLabel = (item: typeof booking.items[0]) => {
    return item.section ? `${item.section}-${item.row}${item.seatNumber}` : `${item.row}${item.seatNumber}`;
  };

  return (
    <div className="bg-gray-50 rounded-lg p-6 space-y-4">
      <h3 className="text-lg font-semibold text-gray-900">Order Summary</h3>

      <div className="space-y-3">
        {booking.items.map((item, index) => (
          <div key={index} className="flex justify-between items-center text-sm">
            <span className="text-gray-600">
              Seat {formatSeatLabel(item)}
            </span>
            <span className="text-gray-900 font-medium">
              {item.price.currency} ${item.price.amount.toFixed(2)}
            </span>
          </div>
        ))}
      </div>

      <div className="border-t border-gray-200 pt-4">
        <div className="flex justify-between items-center">
          <span className="text-base font-semibold text-gray-900">Total</span>
          <span className="text-xl font-bold text-gray-900">
            {booking.totalAmount.currency} ${booking.totalAmount.amount.toFixed(2)}
          </span>
        </div>
      </div>
    </div>
  );
}


