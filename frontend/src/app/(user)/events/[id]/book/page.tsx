'use client';

import { use, useState, useCallback, useEffect } from 'react';
import { useRouter } from 'next/navigation';
import { usePublicEvent } from '@/hooks/events/use-public-event';
import { useCreateBooking } from '@/hooks/bookings/use-create-booking';
import { AuthGuard } from '@/components/guards/auth-guard';
import { PermissionGuard } from '@/components/guards/permission-guard';
import { BaseLayout } from '@/components/layouts/base-layout';
import { SeatGrid } from '@/components/bookings/seat-grid';
import { BookingSummary } from '@/components/bookings/booking-summary';
import { FormButton } from '@/components/forms/form-button';
import { CardSkeleton } from '@/components/loading/skeleton';
import { Seat as SeatType } from '@/types/bookings';
import { logger } from '@/lib/logging/logger';
import Link from 'next/link';

interface BookEventPageProps {
  params: Promise<{ id: string }>;
}

const MAX_SEATS_PER_BOOKING = 10;

export default function BookEventPage({ params }: BookEventPageProps) {
  const { id: eventId } = use(params);
  const router = useRouter();
  const { data: event, isLoading: eventLoading, error: eventError } = usePublicEvent(eventId);
  const createBookingMutation = useCreateBooking();
  
  const [selectedSeats, setSelectedSeats] = useState<SeatType[]>([]);
  const [lockedSeats] = useState<SeatType[]>([]); // In production, fetch from API

  const handleSeatToggle = useCallback((seat: SeatType) => {
    setSelectedSeats((prev) => {
      const isSelected = prev.some(
        (s) => s.row === seat.row && s.number === seat.number && s.section === seat.section
      );

      if (isSelected) {
        return prev.filter(
          (s) => !(s.row === seat.row && s.number === seat.number && s.section === seat.section)
        );
      } else {
        if (prev.length >= MAX_SEATS_PER_BOOKING) {
          return prev;
        }
        return [...prev, seat];
      }
    });
  }, []);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();

    if (selectedSeats.length === 0) {
      return;
    }

    createBookingMutation.mutate({
      eventId,
      seats: selectedSeats,
    });
  };

  const handleConflictError = () => {
    // Refresh page to get updated seat availability
    router.refresh();
  };

  useEffect(() => {
    if (createBookingMutation.error) {
      logger.error('Booking creation failed', createBookingMutation.error as Error, { eventId });
    }
  }, [createBookingMutation.error, eventId]);

  if (eventLoading) {
    return (
      <AuthGuard>
        <PermissionGuard permission="bookings.create">
          <BaseLayout>
            <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
              <CardSkeleton />
            </div>
          </BaseLayout>
        </PermissionGuard>
      </AuthGuard>
    );
  }

  if (eventError || !event) {
    return (
      <AuthGuard>
        <PermissionGuard permission="bookings.create">
          <BaseLayout>
            <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
              <div className="bg-red-50 border border-red-200 rounded-md p-4">
                <h3 className="text-sm font-medium text-red-800">Event not found</h3>
                <p className="mt-2 text-sm text-red-700">
                  {(eventError as Error)?.message || 'The event you are looking for does not exist.'}
                </p>
                <Link href="/events" className="mt-4 inline-block text-sm text-red-800 hover:text-red-900">
                  ← Back to Events
                </Link>
              </div>
            </div>
          </BaseLayout>
        </PermissionGuard>
      </AuthGuard>
    );
  }

  const startDate = new Date(event.schedule.startDateTime);

  return (
    <AuthGuard>
      <PermissionGuard permission="bookings.create">
        <BaseLayout>
          <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
            <Link
              href={`/events/${eventId}`}
              className="text-sm text-blue-600 hover:text-blue-800 mb-4 inline-block"
            >
              ← Back to Event
            </Link>

            <div className="mb-6">
              <h1 className="text-3xl font-bold text-gray-900">Select Your Seats</h1>
              <p className="mt-2 text-gray-600">{event.title}</p>
            </div>

            {/* Conflict Error */}
            {createBookingMutation.error && (
              <div className="mb-6 bg-red-50 border border-red-200 rounded-md p-4">
                <div className="flex">
                  <div className="flex-shrink-0">
                    <svg
                      className="h-5 w-5 text-red-400"
                      viewBox="0 0 20 20"
                      fill="currentColor"
                    >
                      <path
                        fillRule="evenodd"
                        d="M10 18a8 8 0 100-16 8 8 0 000 16zM8.707 7.293a1 1 0 00-1.414 1.414L8.586 10l-1.293 1.293a1 1 0 101.414 1.414L10 11.414l1.293 1.293a1 1 0 001.414-1.414L11.414 10l1.293-1.293a1 1 0 00-1.414-1.414L10 8.586 8.707 7.293z"
                        clipRule="evenodd"
                      />
                    </svg>
                  </div>
                  <div className="ml-3 flex-1">
                    <h3 className="text-sm font-medium text-red-800">Seat selection conflict</h3>
                    <div className="mt-2 text-sm text-red-700">
                      <p>
                        {(createBookingMutation.error as Error)?.message ||
                          'One or more selected seats are no longer available. Please select different seats.'}
                      </p>
                    </div>
                    <div className="mt-4">
                      <button
                        onClick={handleConflictError}
                        className="text-sm font-medium text-red-800 hover:text-red-900"
                      >
                        Refresh seat availability →
                      </button>
                    </div>
                  </div>
                </div>
              </div>
            )}

            <form onSubmit={handleSubmit} className="space-y-8">
              <div className="grid grid-cols-1 lg:grid-cols-3 gap-8">
                {/* Seat Selection */}
                <div className="lg:col-span-2">
                  <div className="bg-white rounded-lg shadow-md p-6">
                    <SeatGrid
                      eventId={eventId}
                      selectedSeats={selectedSeats}
                      onSeatToggle={handleSeatToggle}
                      maxSeats={MAX_SEATS_PER_BOOKING}
                      lockedSeats={lockedSeats}
                    />
                  </div>
                </div>

                {/* Booking Summary */}
                <div className="lg:col-span-1">
                  <div className="sticky top-4">
                    <BookingSummary
                      selectedSeats={selectedSeats}
                      seatPrice={event.price}
                      currency="USD"
                      eventTitle={event.title}
                      eventDate={startDate}
                    />

                    <div className="mt-6">
                      <FormButton
                        isLoading={createBookingMutation.isPending}
                        disabled={selectedSeats.length === 0}
                      >
                        {selectedSeats.length === 0
                          ? 'Select seats to continue'
                          : `Reserve ${selectedSeats.length} ${selectedSeats.length === 1 ? 'seat' : 'seats'}`}
                      </FormButton>
                    </div>
                  </div>
                </div>
              </div>
            </form>
          </div>
        </BaseLayout>
      </PermissionGuard>
    </AuthGuard>
  );
}

