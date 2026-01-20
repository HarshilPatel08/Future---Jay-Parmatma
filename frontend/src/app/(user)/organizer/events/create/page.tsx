'use client';

import { useRouter } from 'next/navigation';
import { AuthGuard } from '@/components/guards/auth-guard';
import { PermissionGuard } from '@/components/guards/permission-guard';
import { BaseLayout } from '@/components/layouts/base-layout';
import { EventForm } from '@/components/organizer/event-form';
import { useCreateEvent } from '@/hooks/organizer/use-create-event';
import { CreateEventRequest } from '@/types/organizer-events';
import Link from 'next/link';

export default function CreateEventPage() {
  const router = useRouter();
  const createEventMutation = useCreateEvent();

  const handleSubmit = async (data: CreateEventRequest) => {
    createEventMutation.mutate(data);
  };

  const handleCancel = () => {
    router.push('/organizer/events');
  };

  return (
    <AuthGuard>
      <PermissionGuard permission="events.create">
        <BaseLayout>
          <div className="max-w-4xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
            <Link
              href="/organizer/events"
              className="text-sm text-blue-600 hover:text-blue-800 mb-4 inline-block"
            >
              ← Back to Events
            </Link>

            <div className="mb-6">
              <h1 className="text-3xl font-bold text-gray-900">Create New Event</h1>
              <p className="mt-2 text-gray-600">Fill in the details to create your event</p>
            </div>

            {createEventMutation.error && (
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
                    <h3 className="text-sm font-medium text-red-800">Error creating event</h3>
                    <div className="mt-2 text-sm text-red-700">
                      <p>{(createEventMutation.error as Error)?.message || 'An error occurred while creating the event.'}</p>
                    </div>
                  </div>
                </div>
              </div>
            )}

            <EventForm
              onSubmit={handleSubmit}
              isLoading={createEventMutation.isPending}
              onCancel={handleCancel}
            />
          </div>
        </BaseLayout>
      </PermissionGuard>
    </AuthGuard>
  );
}


