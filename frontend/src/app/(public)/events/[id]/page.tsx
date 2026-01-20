'use client';

import { use, useEffect } from 'react';
import { usePublicEvent } from '@/hooks/events/use-public-event';
import { BaseLayout } from '@/components/layouts/base-layout';
import { CardSkeleton } from '@/components/loading/skeleton';
import { format } from 'date-fns';
import { EventCategory, LocationType } from '@/types/events';
import { logger } from '@/lib/logging/logger';
import Link from 'next/link';

interface EventDetailPageProps {
  params: Promise<{ id: string }>;
}

const categoryLabels: Record<EventCategory, string> = {
  [EventCategory.Music]: 'Music',
  [EventCategory.Sports]: 'Sports',
  [EventCategory.Conference]: 'Conference',
  [EventCategory.Workshop]: 'Workshop',
  [EventCategory.Festival]: 'Festival',
  [EventCategory.Theater]: 'Theater',
  [EventCategory.Comedy]: 'Comedy',
  [EventCategory.Networking]: 'Networking',
  [EventCategory.Other]: 'Other',
};

const locationTypeLabels: Record<LocationType, string> = {
  [LocationType.Online]: 'Online',
  [LocationType.Offline]: 'In-Person',
  [LocationType.Hybrid]: 'Hybrid',
};

export default function EventDetailPage({ params }: EventDetailPageProps) {
  const { id } = use(params);
  const { data: event, isLoading, error } = usePublicEvent(id);

  useEffect(() => {
    if (error) {
      logger.error('Error loading event', error as Error, { eventId: id });
    }
  }, [error, id]);

  if (isLoading) {
    return (
      <BaseLayout>
        <div className="max-w-4xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
          <CardSkeleton />
        </div>
      </BaseLayout>
    );
  }

  if (error || !event) {
    return (
      <BaseLayout>
        <div className="max-w-4xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
          <div className="bg-red-50 border border-red-200 rounded-md p-4">
            <div className="flex">
              <div className="flex-shrink-0">
                <svg className="h-5 w-5 text-red-400" viewBox="0 0 20 20" fill="currentColor">
                  <path
                    fillRule="evenodd"
                    d="M10 18a8 8 0 100-16 8 8 0 000 16zM8.707 7.293a1 1 0 00-1.414 1.414L8.586 10l-1.293 1.293a1 1 0 101.414 1.414L10 11.414l1.293 1.293a1 1 0 001.414-1.414L11.414 10l1.293-1.293a1 1 0 00-1.414-1.414L10 8.586 8.707 7.293z"
                    clipRule="evenodd"
                  />
                </svg>
              </div>
              <div className="ml-3">
                <h3 className="text-sm font-medium text-red-800">Event not found</h3>
                <div className="mt-2 text-sm text-red-700">
                  <p>{(error as Error)?.message || 'The event you are looking for does not exist or is no longer available.'}</p>
                </div>
                <div className="mt-4">
                  <Link
                    href="/events"
                    className="text-sm font-medium text-red-800 hover:text-red-900"
                  >
                    ← Back to Events
                  </Link>
                </div>
              </div>
            </div>
          </div>
        </div>
      </BaseLayout>
    );
  }

  const startDate = new Date(event.schedule.startDateTime);
  const endDate = new Date(event.schedule.endDateTime);
  const formattedStartDate = format(startDate, 'EEEE, MMMM d, yyyy');
  const formattedStartTime = format(startDate, 'h:mm a');
  const formattedEndTime = format(endDate, 'h:mm a');

  const locationDisplay =
    event.location.type === LocationType.Online
      ? event.location.onlineUrl || 'Online'
      : event.location.venueName || event.location.address || 'Location TBD';

  const fullAddress =
    event.location.type !== LocationType.Online
      ? [
          event.location.address,
          event.location.city,
          event.location.state,
          event.location.country,
          event.location.postalCode,
        ]
          .filter(Boolean)
          .join(', ')
      : null;

  return (
    <>
      {/* SEO Metadata - Note: In App Router, metadata should be exported, but since this is a client component, we use head */}
      <head>
        <title>{`${event.title} | Event Ticketing Platform`}</title>
        <meta name="description" content={event.description.substring(0, 160)} />
        <meta property="og:title" content={event.title} />
        <meta property="og:description" content={event.description.substring(0, 160)} />
        <meta property="og:type" content="website" />
        <meta name="twitter:card" content="summary_large_image" />
        <meta name="twitter:title" content={event.title} />
        <meta name="twitter:description" content={event.description.substring(0, 160)} />
      </head>
      <BaseLayout>
        <div className="max-w-4xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
          <Link
            href="/events"
            className="text-sm text-blue-600 hover:text-blue-800 mb-4 inline-block"
          >
            ← Back to Events
          </Link>

          <article className="bg-white rounded-lg shadow-lg overflow-hidden">
            {/* Header */}
            <div className="bg-gradient-to-r from-blue-600 to-blue-800 px-6 py-8 text-white">
              <div className="flex justify-between items-start mb-4">
                <span className="px-3 py-1 text-sm font-medium bg-white bg-opacity-20 rounded-full">
                  {categoryLabels[event.category]}
                </span>
                <span className="px-3 py-1 text-sm font-medium bg-white bg-opacity-20 rounded-full">
                  {locationTypeLabels[event.location.type]}
                </span>
              </div>
              <h1 className="text-4xl font-bold mb-2">{event.title}</h1>
              <p className="text-blue-100 text-lg">{event.description.substring(0, 150)}...</p>
            </div>

            {/* Content */}
            <div className="px-6 py-8">
              {/* Description */}
              <div className="mb-8">
                <h2 className="text-2xl font-semibold text-gray-900 mb-4">About this event</h2>
                <p className="text-gray-700 whitespace-pre-line">{event.description}</p>
              </div>

              {/* Details Grid */}
              <div className="grid grid-cols-1 md:grid-cols-2 gap-6 mb-8">
                {/* Date & Time */}
                <div className="bg-gray-50 rounded-lg p-4">
                  <h3 className="text-sm font-medium text-gray-500 mb-2">Date & Time</h3>
                  <p className="text-lg font-semibold text-gray-900">{formattedStartDate}</p>
                  <p className="text-gray-600">
                    {formattedStartTime} - {formattedEndTime}
                  </p>
                  <p className="text-sm text-gray-500 mt-1">{event.schedule.timezone}</p>
                </div>

                {/* Location */}
                <div className="bg-gray-50 rounded-lg p-4">
                  <h3 className="text-sm font-medium text-gray-500 mb-2">Location</h3>
                  <p className="text-lg font-semibold text-gray-900">{locationDisplay}</p>
                  {fullAddress && <p className="text-gray-600">{fullAddress}</p>}
                  {event.location.type === LocationType.Online && event.location.onlineUrl && (
                    <a
                      href={event.location.onlineUrl}
                      target="_blank"
                      rel="noopener noreferrer"
                      className="text-blue-600 hover:text-blue-800 text-sm mt-2 inline-block"
                    >
                      Join Online →
                    </a>
                  )}
                </div>

                {/* Availability */}
                <div className="bg-gray-50 rounded-lg p-4">
                  <h3 className="text-sm font-medium text-gray-500 mb-2">Availability</h3>
                  <p className="text-lg font-semibold text-gray-900">
                    {event.availableSpots} {event.availableSpots === 1 ? 'spot' : 'spots'} available
                  </p>
                  <p className="text-gray-600">
                    {event.currentBookings} of {event.maximumAttendees} booked
                  </p>
                </div>

                {/* Price */}
                <div className="bg-gray-50 rounded-lg p-4">
                  <h3 className="text-sm font-medium text-gray-500 mb-2">Price</h3>
                  <p className="text-3xl font-bold text-gray-900">${event.price.toFixed(2)}</p>
                  <p className="text-sm text-gray-500 mt-1">per ticket</p>
                </div>
              </div>

              {/* Tags */}
              {event.tags.length > 0 && (
                <div className="mb-8">
                  <h3 className="text-sm font-medium text-gray-500 mb-2">Tags</h3>
                  <div className="flex flex-wrap gap-2">
                    {event.tags.map((tag, index) => (
                      <span
                        key={index}
                        className="px-3 py-1 text-sm bg-gray-100 text-gray-700 rounded-full"
                      >
                        {tag}
                      </span>
                    ))}
                  </div>
                </div>
              )}

              {/* CTA Button */}
              <div className="border-t border-gray-200 pt-6">
                {event.availableSpots > 0 ? (
                  <Link
                    href={`/bookings/create?eventId=${event.id}`}
                    className="w-full md:w-auto inline-flex justify-center items-center px-6 py-3 border border-transparent text-base font-medium rounded-md text-white bg-blue-600 hover:bg-blue-700 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-blue-500"
                  >
                    Book Now
                  </Link>
                ) : (
                  <button
                    disabled
                    className="w-full md:w-auto inline-flex justify-center items-center px-6 py-3 border border-transparent text-base font-medium rounded-md text-white bg-gray-400 cursor-not-allowed"
                  >
                    Sold Out
                  </button>
                )}
              </div>
            </div>
          </article>
        </div>
      </BaseLayout>
    </>
  );
}
