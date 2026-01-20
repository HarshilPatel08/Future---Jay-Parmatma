'use client';

import { Seat as SeatType, Money } from '@/types/bookings';
import { format } from 'date-fns';

interface BookingSummaryProps {
  selectedSeats: SeatType[];
  seatPrice: number;
  currency?: string;
  eventTitle?: string;
  eventDate?: Date;
}

export function BookingSummary({
  selectedSeats,
  seatPrice,
  currency = 'USD',
  eventTitle,
  eventDate,
}: BookingSummaryProps) {
  const totalAmount = selectedSeats.length * seatPrice;

  const formatSeatLabel = (seat: SeatType) => {
    return seat.section ? `${seat.section}-${seat.row}${seat.number}` : `${seat.row}${seat.number}`;
  };

  return (
    <div className="bg-gray-50 rounded-lg p-6 space-y-4">
      <h3 className="text-lg font-semibold text-gray-900">Booking Summary</h3>

      {eventTitle && (
        <div>
          <p className="text-sm text-gray-600">Event</p>
          <p className="font-medium text-gray-900">{eventTitle}</p>
        </div>
      )}

      {eventDate && (
        <div>
          <p className="text-sm text-gray-600">Date</p>
          <p className="font-medium text-gray-900">{format(eventDate, 'EEEE, MMMM d, yyyy')}</p>
        </div>
      )}

      <div>
        <p className="text-sm text-gray-600 mb-2">Selected Seats ({selectedSeats.length})</p>
        <div className="flex flex-wrap gap-2">
          {selectedSeats.map((seat, index) => (
            <span
              key={index}
              className="px-2 py-1 bg-blue-100 text-blue-800 rounded text-sm font-medium"
            >
              {formatSeatLabel(seat)}
            </span>
          ))}
        </div>
      </div>

      <div className="border-t border-gray-200 pt-4 space-y-2">
        <div className="flex justify-between text-sm">
          <span className="text-gray-600">
            {selectedSeats.length} {selectedSeats.length === 1 ? 'seat' : 'seats'} × ${seatPrice.toFixed(2)}
          </span>
          <span className="text-gray-900">${(selectedSeats.length * seatPrice).toFixed(2)}</span>
        </div>
        <div className="flex justify-between text-lg font-bold border-t border-gray-200 pt-2">
          <span className="text-gray-900">Total</span>
          <span className="text-gray-900">
            {currency} ${totalAmount.toFixed(2)}
          </span>
        </div>
      </div>
    </div>
  );
}


