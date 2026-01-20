'use client';

import { use, useState } from 'react';
import { useRouter } from 'next/navigation';
import { AuthGuard } from '@/components/guards/auth-guard';
import { PermissionGuard } from '@/components/guards/permission-guard';
import { BaseLayout } from '@/components/layouts/base-layout';
import { useOrganizerEvent } from '@/hooks/organizer/use-organizer-event';
import { useApproveEvent } from '@/hooks/admin/use-approve-event';
import { useRejectEvent } from '@/hooks/admin/use-reject-event';
import { ConfirmationDialog } from '@/components/admin/confirmation-dialog';
import { StatusBadge } from '@/components/dashboard/status-badge';
import { EventStatus, LocationType } from '@/types/events';
import { format } from 'date-fns';
import Link from 'next/link';
import { CardSkeleton } from '@/components/loading/skeleton';

interface AdminEventReviewPageProps {
  params: Promise<{ id: string }>;
}

export default function AdminEventReviewPage({ params }: AdminEventReviewPageProps) {
  const { id: eventId } = use(params);
  const router = useRouter();
  const { data: event, isLoading, error } = useOrganizerEvent(eventId);
  const approveMutation = useApproveEvent(eventId);
  const rejectMutation = useRejectEvent(eventId);

  const [showApproveDialog, setShowApproveDialog] = useState(false);
  const [showRejectDialog, setShowRejectDialog] = useState(false);
  const [rejectReason, setRejectReason] = useState('');
  const [adminNotes, setAdminNotes] = useState('');

  const handleApprove = () => {
    approveMutation.mutate(
      { adminNotes: adminNotes || undefined },
      {
        onSuccess: () => {
          setShowApproveDialog(false);
          router.push('/admin/events/pending');
        },
      }
    );
  };

  const handleReject = () => {
    if (!rejectReason.trim()) {
      alert('Please provide a rejection reason');
      return;
    }
    rejectMutation.mutate(
      { reason: rejectReason },
      {
        onSuccess: () => {
          setShowRejectDialog(false);
          router.push('/admin/events/pending');
        },
      }
    );
  };

  if (isLoading) {
    return (
      <AuthGuard>
        <PermissionGuard permission="events.approve">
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
        <PermissionGuard permission="events.approve">
          <BaseLayout>
            <div className="max-w-4xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
              <div className="bg-red-50 border border-red-200 rounded-md p-4">
                <h3 className="text-sm font-medium text-red-800">Event not found</h3>
                <p className="mt-2 text-sm text-red-700">
                  {(error as Error)?.message || 'The event you are looking for does not exist.'}
                </p>
                <Link href="/admin/events/pending" className="mt-4 inline-block text-sm text-red-800 hover:text-red-900">
                  ← Back to Pending Events
                </Link>
              </div>
            </div>
          </BaseLayout>
        </PermissionGuard>
      </AuthGuard>
    );
  }

  const canApprove = event.status === EventStatus.PendingApproval;
  const canReject = event.status === EventStatus.PendingApproval;

  const locationDetails = () => {
    switch (event.location.type) {
      case LocationType.Online:
        return (
          <>
            <p>Online Event</p>
            {event.location.onlineUrl && (
              <p>
                URL: <a href={event.location.onlineUrl} target="_blank" rel="noopener noreferrer" className="text-blue-600 hover:underline">{event.location.onlineUrl}</a>
              </p>
            )}
            {event.location.platformName && <p>Platform: {event.location.platformName}</p>}
          </>
        );
      case LocationType.Offline:
        return (
          <>
            {event.location.venueName && <p className="font-semibold">{event.location.venueName}</p>}
            {event.location.address && <p>{event.location.address}</p>}
            {event.location.city && <p>{event.location.city}, {event.location.state} {event.location.postalCode}</p>}
            {event.location.country && <p>{event.location.country}</p>}
          </>
        );
      case LocationType.Hybrid:
        return (
          <>
            <p className="font-semibold">Hybrid Event</p>
            {event.location.onlineUrl && (
              <p>
                Online: <a href={event.location.onlineUrl} target="_blank" rel="noopener noreferrer" className="text-blue-600 hover:underline">{event.location.platformName || event.location.onlineUrl}</a>
              </p>
            )}
            {event.location.venueName && <p>In-Person: {event.location.venueName}, {event.location.city}</p>}
          </>
        );
      default:
        return <p>Location details unavailable.</p>;
    }
  };

  return (
    <AuthGuard>
      <PermissionGuard permission="events.approve">
        <BaseLayout>
          <div className="max-w-4xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
            <Link
              href="/admin/events/pending"
              className="text-sm text-blue-600 hover:text-blue-800 mb-4 inline-block"
            >
              ← Back to Pending Events
            </Link>

            <div className="mb-6 flex items-center justify-between">
              <div>
                <h1 className="text-3xl font-bold text-gray-900">Event Review</h1>
                <p className="mt-2 text-gray-600">{event.title}</p>
              </div>
              <StatusBadge status={event.status} type="event" />
            </div>

            {/* Error Banners */}
            {(approveMutation.error || rejectMutation.error) && (
              <div className="mb-6 bg-red-50 border border-red-200 rounded-md p-4">
                <div className="flex">
                  <div className="flex-shrink-0">
                    <svg className="h-5 w-5 text-red-400" viewBox="0 0 20 20" fill="currentColor">
                      <path fillRule="evenodd" d="M10 18a8 8 0 100-16 8 8 0 000 16zM8.707 7.293a1 1 0 00-1.414 1.414L8.586 10l-1.293 1.293a1 1 0 101.414 1.414L10 11.414l1.293 1.293a1 1 0 001.414-1.414L11.414 10l1.293-1.293a1 1 0 00-1.414-1.414L10 8.586 8.707 7.293z" clipRule="evenodd" />
                    </svg>
                  </div>
                  <div className="ml-3 flex-1">
                    <h3 className="text-sm font-medium text-red-800">Error</h3>
                    <div className="mt-2 text-sm text-red-700">
                      <p>
                        {(approveMutation.error || rejectMutation.error as Error)?.message || 'An error occurred.'}
                      </p>
                    </div>
                  </div>
                </div>
              </div>
            )}

            {/* Event Details */}
            <div className="bg-white rounded-lg shadow p-6 space-y-6">
              <div>
                <h2 className="text-lg font-semibold text-gray-900 mb-2">Event Information</h2>
                <div className="space-y-2">
                  <p><span className="font-medium">Title:</span> {event.title}</p>
                  <p><span className="font-medium">Description:</span> {event.description}</p>
                  <p><span className="font-medium">Category:</span> {event.category}</p>
                  {event.tags && event.tags.length > 0 && (
                    <p>
                      <span className="font-medium">Tags:</span> {event.tags.join(', ')}
                    </p>
                  )}
                </div>
              </div>

              <div>
                <h2 className="text-lg font-semibold text-gray-900 mb-2">Schedule</h2>
                <div className="space-y-1">
                  <p>
                    <span className="font-medium">Start:</span>{' '}
                    {format(new Date(event.schedule.startDateTime), 'PPpp')} ({event.schedule.timezone})
                  </p>
                  <p>
                    <span className="font-medium">End:</span>{' '}
                    {format(new Date(event.schedule.endDateTime), 'PPpp')} ({event.schedule.timezone})
                  </p>
                </div>
              </div>

              <div>
                <h2 className="text-lg font-semibold text-gray-900 mb-2">Location</h2>
                <div className="space-y-1">{locationDetails()}</div>
              </div>

              <div>
                <h2 className="text-lg font-semibold text-gray-900 mb-2">Capacity & Pricing</h2>
                <div className="space-y-1">
                  <p><span className="font-medium">Maximum Attendees:</span> {event.maximumAttendees}</p>
                  <p><span className="font-medium">Available Spots:</span> {event.availableSpots}</p>
                  <p><span className="font-medium">Price per Ticket:</span> ${event.price.toFixed(2)}</p>
                </div>
              </div>

              <div>
                <h2 className="text-lg font-semibold text-gray-900 mb-2">Organizer</h2>
                <p>Organizer ID: {event.organizerId}</p>
              </div>
            </div>

            {/* Action Buttons */}
            {canApprove && canReject && (
              <div className="mt-6 flex gap-4">
                <button
                  onClick={() => setShowApproveDialog(true)}
                  disabled={approveMutation.isPending || rejectMutation.isPending}
                  className="px-6 py-3 border border-transparent text-base font-medium rounded-md text-white bg-green-600 hover:bg-green-700 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-green-500 disabled:opacity-50 disabled:cursor-not-allowed"
                >
                  Approve Event
                </button>
                <button
                  onClick={() => setShowRejectDialog(true)}
                  disabled={approveMutation.isPending || rejectMutation.isPending}
                  className="px-6 py-3 border border-gray-300 text-base font-medium rounded-md text-gray-700 bg-white hover:bg-gray-50 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-red-500 disabled:opacity-50 disabled:cursor-not-allowed"
                >
                  Reject Event
                </button>
              </div>
            )}

            {/* Approve Dialog */}
            <ConfirmationDialog
              isOpen={showApproveDialog}
              onClose={() => setShowApproveDialog(false)}
              onConfirm={handleApprove}
              title="Approve Event"
              message="Are you sure you want to approve this event? It will be published and made available to users."
              confirmText="Approve"
              variant="info"
              isLoading={approveMutation.isPending}
            />

            {/* Reject Dialog */}
            {showRejectDialog && (
              <div className="fixed inset-0 z-50 overflow-y-auto">
                <div className="flex min-h-full items-center justify-center p-4">
                  <div className="fixed inset-0 bg-black bg-opacity-25" onClick={() => setShowRejectDialog(false)} />
                  <div className="relative bg-white rounded-lg shadow-xl p-6 w-full max-w-md">
                    <h3 className="text-lg font-medium text-gray-900 mb-4">Reject Event</h3>
                    <p className="text-sm text-gray-600 mb-4">
                      Please provide a reason for rejecting this event. The organizer will be notified.
                    </p>
                    <textarea
                      value={rejectReason}
                      onChange={(e) => setRejectReason(e.target.value)}
                      placeholder="Enter rejection reason..."
                      rows={4}
                      className="w-full px-3 py-2 border border-gray-300 rounded-md shadow-sm focus:outline-none focus:ring-blue-500 focus:border-blue-500 sm:text-sm"
                      required
                    />
                    <div className="mt-6 flex gap-3 justify-end">
                      <button
                        type="button"
                        onClick={() => setShowRejectDialog(false)}
                        className="px-4 py-2 border border-gray-300 text-sm font-medium rounded-md text-gray-700 bg-white hover:bg-gray-50"
                        disabled={rejectMutation.isPending}
                      >
                        Cancel
                      </button>
                      <button
                        type="button"
                        onClick={handleReject}
                        disabled={!rejectReason.trim() || rejectMutation.isPending}
                        className="px-4 py-2 border border-transparent text-sm font-medium rounded-md text-white bg-red-600 hover:bg-red-700 disabled:opacity-50 disabled:cursor-not-allowed"
                      >
                        {rejectMutation.isPending ? 'Rejecting...' : 'Reject Event'}
                      </button>
                    </div>
                  </div>
                </div>
              </div>
            )}
          </div>
        </BaseLayout>
      </PermissionGuard>
    </AuthGuard>
  );
}

