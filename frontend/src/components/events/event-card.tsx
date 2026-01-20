'use client';

import Link from 'next/link';
import { EventListItem } from '@/types/events';
import { format } from 'date-fns';
import { EventCategory, LocationType } from '@/types/events';

interface EventCardProps {
  event: EventListItem;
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

export function EventCard({ event }: EventCardProps) {
  const startDate = new Date(event.schedule.startDateTime);
  const formattedDate = format(startDate, 'MMM d, yyyy');
  const formattedTime = format(startDate, 'h:mm a');

  const locationDisplay =
    event.location.type === LocationType.Online
      ? event.location.platformName || 'Online'
      : event.location.city || event.location.venueName || 'Location TBD';

  return (
    <Link href={`/events/${event.id}`}>
      <div className="bg-white rounded-lg shadow-md hover:shadow-lg transition-shadow overflow-hidden cursor-pointer">
        <div className="p-6">
          <div className="flex justify-between items-start mb-2">
            <h3 className="text-xl font-semibold text-gray-900 line-clamp-2">{event.title}</h3>
            <span className="ml-2 px-2 py-1 text-xs font-medium bg-blue-100 text-blue-800 rounded">
              {categoryLabels[event.category]}
            </span>
          </div>

          <div className="space-y-2 text-sm text-gray-600">
            <div className="flex items-center">
              <svg
                className="w-4 h-4 mr-2"
                fill="none"
                stroke="currentColor"
                viewBox="0 0 24 24"
              >
                <path
                  strokeLinecap="round"
                  strokeLinejoin="round"
                  strokeWidth={2}
                  d="M8 7V3m8 4V3m-9 8h10M5 21h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v12a2 2 0 002 2z"
                />
              </svg>
              <span>
                {formattedDate} at {formattedTime}
              </span>
            </div>

            <div className="flex items-center">
              <svg
                className="w-4 h-4 mr-2"
                fill="none"
                stroke="currentColor"
                viewBox="0 0 24 24"
              >
                <path
                  strokeLinecap="round"
                  strokeLinejoin="round"
                  strokeWidth={2}
                  d="M17.657 16.657L13.414 20.9a1.998 1.998 0 01-2.827 0l-4.244-4.243a8 8 0 1111.314 0z"
                />
                <path
                  strokeLinecap="round"
                  strokeLinejoin="round"
                  strokeWidth={2}
                  d="M15 11a3 3 0 11-6 0 3 3 0 016 0z"
                />
              </svg>
              <span>
                {locationTypeLabels[event.location.type]} • {locationDisplay}
              </span>
            </div>

            <div className="flex items-center justify-between pt-2">
              <div className="flex items-center">
                <svg
                  className="w-4 h-4 mr-2"
                  fill="none"
                  stroke="currentColor"
                  viewBox="0 0 24 24"
                >
                  <path
                    strokeLinecap="round"
                    strokeLinejoin="round"
                    strokeWidth={2}
                    d="M12 4.354a4 4 0 110 5.292M15 21H3v-1a6 6 0 0112 0v1zm0 0h6v-1a6 6 0 00-9-5.197M13 7a4 4 0 11-8 0 4 4 0 018 0z"
                  />
                </svg>
                <span>
                  {event.availableSpots} {event.availableSpots === 1 ? 'spot' : 'spots'} available
                </span>
              </div>
              <div className="text-lg font-bold text-gray-900">
                ${event.price.toFixed(2)}
              </div>
            </div>
          </div>
        </div>
      </div>
    </Link>
  );
}


