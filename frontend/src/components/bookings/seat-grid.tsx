'use client';

import { useState, useMemo } from 'react';
import { Seat as SeatType } from '@/types/bookings';
import { Seat, SeatState } from './seat';
import { usePublicEvent } from '@/hooks/events/use-public-event';

interface SeatGridProps {
  eventId: string;
  selectedSeats: SeatType[];
  onSeatToggle: (seat: SeatType) => void;
  maxSeats?: number;
  lockedSeats?: SeatType[];
}

// Mock seat layout generator - In production, this would come from the API
function generateSeatLayout(rows: number = 10, seatsPerRow: number = 20): SeatType[] {
  const seats: SeatType[] = [];
  const sections = ['A', 'B', 'C'];
  
  for (let sectionIndex = 0; sectionIndex < sections.length; sectionIndex++) {
    const section = sections[sectionIndex];
    for (let row = 1; row <= rows; row++) {
      for (let seatNum = 1; seatNum <= seatsPerRow; seatNum++) {
        seats.push({
          row: String.fromCharCode(64 + row), // A, B, C, etc.
          number: seatNum.toString(),
          section: section,
        });
      }
    }
  }
  
  return seats;
}

export function SeatGrid({
  eventId,
  selectedSeats,
  onSeatToggle,
  maxSeats = 10,
  lockedSeats = [],
}: SeatGridProps) {
  const { data: event } = usePublicEvent(eventId);
  const [seatLayout] = useState(() => generateSeatLayout());

  const seatStates = useMemo(() => {
    const states = new Map<string, SeatState>();
    const selectedSeatKeys = new Set(selectedSeats.map(s => `${s.section}-${s.row}-${s.number}`));
    const lockedSeatKeys = new Set(lockedSeats.map(s => `${s.section}-${s.row}-${s.number}`));

    seatLayout.forEach(seat => {
      const key = `${seat.section}-${seat.row}-${seat.number}`;
      if (selectedSeatKeys.has(key)) {
        states.set(key, 'selected');
      } else if (lockedSeatKeys.has(key)) {
        states.set(key, 'locked');
      } else {
        states.set(key, 'available');
      }
    });

    return states;
  }, [selectedSeats, lockedSeats, seatLayout]);

  const handleSeatClick = (seat: SeatType) => {
    const isSelected = selectedSeats.some(
      s => s.row === seat.row && s.number === seat.number && s.section === seat.section
    );

    if (isSelected) {
      // Deselect
      onSeatToggle(seat);
    } else {
      // Check max seats limit
      if (selectedSeats.length >= maxSeats) {
        return;
      }
      // Select
      onSeatToggle(seat);
    }
  };

  // Group seats by section and row
  const groupedSeats = useMemo(() => {
    const grouped: Record<string, Record<string, SeatType[]>> = {};
    
    seatLayout.forEach(seat => {
      const section = seat.section || 'General';
      const row = seat.row;
      
      if (!grouped[section]) {
        grouped[section] = {};
      }
      if (!grouped[section][row]) {
        grouped[section][row] = [];
      }
      
      grouped[section][row].push(seat);
    });

    return grouped;
  }, [seatLayout]);

  const seatPrice = event?.price || 0;

  return (
    <div className="space-y-6">
      {/* Legend */}
      <div className="flex flex-wrap gap-4 text-sm">
        <div className="flex items-center gap-2">
          <div className="w-4 h-4 bg-green-100 border-2 border-green-300 rounded"></div>
          <span>Available</span>
        </div>
        <div className="flex items-center gap-2">
          <div className="w-4 h-4 bg-blue-600 border-2 border-blue-700 rounded"></div>
          <span>Selected</span>
        </div>
        <div className="flex items-center gap-2">
          <div className="w-4 h-4 bg-gray-300 border-2 border-gray-400 rounded"></div>
          <span>Locked</span>
        </div>
        <div className="flex items-center gap-2">
          <div className="w-4 h-4 bg-red-100 border-2 border-red-300 rounded"></div>
          <span>Unavailable</span>
        </div>
      </div>

      {/* Seat Grid */}
      <div className="space-y-8">
        {Object.entries(groupedSeats).map(([section, rows]) => (
          <div key={section} className="space-y-4">
            <h3 className="text-lg font-semibold text-gray-900">Section {section}</h3>
            <div className="space-y-2">
              {Object.entries(rows).map(([row, seats]) => (
                <div key={`${section}-${row}`} className="flex items-center gap-2">
                  <span className="w-8 text-sm font-medium text-gray-600">{row}</span>
                  <div className="flex gap-1 flex-wrap">
                    {seats.map((seat) => {
                      const key = `${seat.section}-${seat.row}-${seat.number}`;
                      const state = seatStates.get(key) || 'available';
                      return (
                        <Seat
                          key={key}
                          seat={seat}
                          state={state}
                          price={seatPrice}
                          onClick={() => handleSeatClick(seat)}
                          disabled={selectedSeats.length >= maxSeats && state !== 'selected'}
                        />
                      );
                    })}
                  </div>
                </div>
              ))}
            </div>
          </div>
        ))}
      </div>

      {/* Max Seats Warning */}
      {selectedSeats.length >= maxSeats && (
        <div className="bg-yellow-50 border border-yellow-200 rounded-md p-3">
          <p className="text-sm text-yellow-800">
            Maximum {maxSeats} {maxSeats === 1 ? 'seat' : 'seats'} per booking.
          </p>
        </div>
      )}
    </div>
  );
}


