'use client';

import { use } from 'react';
import { useRouter } from 'next/navigation';
import { AuthGuard } from '@/components/guards/auth-guard';
import { PermissionGuard } from '@/components/guards/permission-guard';
import { BaseLayout } from '@/components/layouts/base-layout';
import { EventForm } from '@/components/organizer/event-form';
import { useOrganizerEvent } from '@/hooks/organizer/use-organizer-event';
import { useUpdateEvent } from '@/hooks/organizer/use-update-event';
import { useSubmitEvent } from '@/hooks/organizer/use-submit-event';
import { useCancelEvent } from '@/hooks/organizer/use-cancel-event';
import { UpdateEventRequest } from '@/types/organizer-events';
import { EventStatus } from '@/types/events';
import Link from 'next/link';
import { CardSkeleton } from '@/components/loading/skeleton';
import { StatusBadge } from '@/components/dashboard/status-badge';

interface EditEventPageProps {
  params: Promise<{ id: string }>;
}

export default function EditEventPage({ params }: EditEventPageProps) {
  const { id: eventId } = use(params);
  const router = useRouter();
  const { data: event, isLoading, error } = useOrganizerEvent(eventId);
  const updateEventMutation = useUpdateEvent(eventId);
  const submitEventMutation = useSubmitEvent(eventId);
  const cancelEventMutation = useCancelEvent(eventId);

  const handleSubmit = async (data: UpdateEventRequest) => {
    updateEventMutation.mutate(data);
  };

  const handleCancel = () => {
    router.push('/organizer/events');
  };

  const handleSubmitForApproval = async () => {
    if (confirm('Are you sure you want to submit this event for approval? You won\'t be able to edit it until it\'s reviewed.')) {
      submitEventMutation.mutate();
    }
  };

  const handleCancelEvent = async () => {
    const reason = prompt('Please provide a reason for cancelling this event:');
    if (reason) {
      cancelEventMutation.mutate(reason);
    }
  };

  if (isLoading) {
    return (
      <AuthGuard>
        <PermissionGuard permission="events.update">
          <BaseLayout>
            <div className="max-w-4xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
              <CardSkeleton />
            </div>
          </BaseLayout>
        </PermissionGuard>
      </AuthGuard>
    );
  }

  if (error || !event) {
    return (
      <AuthGuard>
        <PermissionGuard permission="events.update">
          <BaseLayout>
            <div className="max-w-4xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
              <div className="bg-red-50 border border-red-200 rounded-md p-4">
                <h3 className="text-sm font-medium text-red-800">Event not found</h3>
                <p className="mt-2 text-sm text-red-700">
                  {(error as Error)?.message || 'The event you are looking for does not exist.'}
                </p>
                <Link href="/organizer/events" className="mt-4 inline-block text-sm text-red-800 hover:text-red-900">
                  ← Back to Events
                </Link>
              </div>
            </div>
          </BaseLayout>
        </PermissionGuard>
      </AuthGuard>
    );
  }

  const canEdit = event.status === EventStatus.Draft || event.status === EventStatus.PendingApproval;
  const canSubmit = event.status === EventStatus.Draft;
  const canCancel = event.status === EventStatus.Approved || event.status === EventStatus.Published;

  return (
    <AuthGuard>
      <PermissionGuard permission="events.update">
        <BaseLayout>
          <div className="max-w-4xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
            <Link
              href="/organizer/events"
              className="text-sm text-blue-600 hover:text-blue-800 mb-4 inline-block"
            >
              ← Back to Events
            </Link>

            <div className="mb-6 flex items-center justify-between">
              <div>
                <h1 className="text-3xl font-bold text-gray-900">Edit Event</h1>
                <p className="mt-2 text-gray-600">{event.title}</p>
              </div>
              <StatusBadge status={event.status} type="booking" />
            </div>

            {/* Error Banners */}
            {(updateEventMutation.error || submitEventMutation.error || cancelEventMutation.error) && (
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
                    <h3 className="text-sm font-medium text-red-800">Error</h3>
                    <div className="mt-2 text-sm text-red-700">
                      <p>
                        {(updateEventMutation.error || submitEventMutation.error || cancelEventMutation.error as Error)?.message ||
                          'An error occurred.'}
                      </p>
                    </div>
                  </div>
                </div>
              </div>
            )}

            {!canEdit && (
              <div className="mb-6 bg-yellow-50 border border-yellow-200 rounded-md p-4">
                <p className="text-sm text-yellow-800">
                  This event cannot be edited in its current status. Only Draft and Pending Approval events can be edited.
                </p>
              </div>
            )}

            <EventForm
              event={event}
              onSubmit={handleSubmit}
              isLoading={updateEventMutation.isPending}
              onCancel={handleCancel}
            />

            {/* Action Buttons */}
            <div className="mt-6 flex gap-4">
              {canSubmit && (
                <button
                  onClick={handleSubmitForApproval}
                  disabled={submitEventMutation.isPending}
                  className="px-6 py-3 border border-transparent text-base font-medium rounded-md text-white bg-green-600 hover:bg-green-700 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-green-500 disabled:opacity-50 disabled:cursor-not-allowed"
                >
                  {submitEventMutation.isPending ? 'Submitting...' : 'Submit for Approval'}
                </button>
              )}
              {canCancel && (
                <button
                  onClick={handleCancelEvent}
                  disabled={cancelEventMutation.isPending}
                  className="px-6 py-3 border border-gray-300 text-base font-medium rounded-md text-gray-700 bg-white hover:bg-gray-50 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-blue-500 disabled:opacity-50 disabled:cursor-not-allowed"
                >
                  {cancelEventMutation.isPending ? 'Cancelling...' : 'Cancel Event'}
                </button>
              )}
            </div>
          </div>
        </BaseLayout>
      </PermissionGuard>
    </AuthGuard>
  );
}


