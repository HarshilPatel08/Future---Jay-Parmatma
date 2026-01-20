'use client';

import { Seat as SeatType } from '@/types/bookings';
import { cn } from '@/lib/utils';

export type SeatState = 'available' | 'selected' | 'locked' | 'unavailable';

interface SeatProps {
  seat: SeatType;
  state: SeatState;
  price?: number;
  onClick?: () => void;
  disabled?: boolean;
}

export function Seat({ seat, state, price, onClick, disabled }: SeatProps) {
  const seatLabel = seat.section ? `${seat.section}-${seat.row}${seat.number}` : `${seat.row}${seat.number}`;

  const baseClasses = 'w-12 h-12 rounded-md border-2 flex flex-col items-center justify-center text-xs font-medium transition-all cursor-pointer';
  
  const stateClasses = {
    available: 'bg-green-100 border-green-300 text-green-800 hover:bg-green-200 hover:border-green-400',
    selected: 'bg-blue-600 border-blue-700 text-white hover:bg-blue-700',
    locked: 'bg-gray-300 border-gray-400 text-gray-600 cursor-not-allowed opacity-60',
    unavailable: 'bg-red-100 border-red-300 text-red-800 cursor-not-allowed opacity-60',
  };

  const handleClick = () => {
    if (!disabled && state === 'available' && onClick) {
      onClick();
    }
  };

  return (
    <button
      type="button"
      onClick={handleClick}
      disabled={disabled || state !== 'available'}
      className={cn(baseClasses, stateClasses[state], disabled && 'opacity-50 cursor-not-allowed')}
      aria-label={`Seat ${seatLabel} - ${state}`}
      title={price ? `Seat ${seatLabel} - $${price.toFixed(2)}` : `Seat ${seatLabel}`}
    >
      <span className="font-semibold">{seat.row}</span>
      <span>{seat.number}</span>
      {price && state === 'selected' && (
        <span className="text-[10px] mt-0.5">${price.toFixed(0)}</span>
      )}
    </button>
  );
}


