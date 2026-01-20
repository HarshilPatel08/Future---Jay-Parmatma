'use client';

import { use, useEffect, useState } from 'react';
import { useRouter, useSearchParams } from 'next/navigation';
import { loadStripe } from '@stripe/stripe-js';
import { Elements } from '@stripe/react-stripe-js';
import { useBooking } from '@/hooks/bookings/use-booking';
import { useCreatePaymentIntent } from '@/hooks/payments/use-create-payment-intent';
import { useConfirmPayment } from '@/hooks/payments/use-confirm-payment';
import { useCancelPayment } from '@/hooks/payments/use-cancel-payment';
import { AuthGuard } from '@/components/guards/auth-guard';
import { PermissionGuard } from '@/components/guards/permission-guard';
import { BaseLayout } from '@/components/layouts/base-layout';
import { StripePaymentForm } from '@/components/payments/stripe-payment-form';
import { PaymentSummary } from '@/components/payments/payment-summary';
import { CardSkeleton } from '@/components/loading/skeleton';
import { BookingStatus } from '@/types/bookings';
import { logger } from '@/lib/logging/logger';
import Link from 'next/link';

interface PayBookingPageProps {
  params: Promise<{ id: string }>;
}

// Initialize Stripe
const stripePromise = loadStripe(process.env.NEXT_PUBLIC_STRIPE_PUBLISHABLE_KEY || '');

export default function PayBookingPage({ params }: PayBookingPageProps) {
  const { id: bookingId } = use(params);
  const router = useRouter();
  const searchParams = useSearchParams();
  const { data: booking, isLoading: bookingLoading, error: bookingError } = useBooking(bookingId);
  const createPaymentIntentMutation = useCreatePaymentIntent();
  const confirmPaymentMutation = useConfirmPayment();
  const cancelPaymentMutation = useCancelPayment();

  const [clientSecret, setClientSecret] = useState<string | null>(null);
  const [paymentIntentId, setPaymentIntentId] = useState<string | null>(null);

  // Check if payment intent already exists in URL (from redirect)
  useEffect(() => {
    const intentId = searchParams.get('payment_intent');
    const intentClientSecret = searchParams.get('payment_intent_client_secret');
    
    if (intentId && intentClientSecret && booking) {
      setPaymentIntentId(intentId);
      setClientSecret(intentClientSecret);
    }
  }, [searchParams, booking]);

  // Create payment intent when booking is loaded
  useEffect(() => {
    if (booking && booking.status === BookingStatus.Reserved && !clientSecret) {
      createPaymentIntentMutation.mutate({ bookingId });
    }
  }, [booking, bookingId, clientSecret]);

  // Handle payment intent creation success
  useEffect(() => {
    if (createPaymentIntentMutation.data) {
      setClientSecret(createPaymentIntentMutation.data.clientSecret);
      setPaymentIntentId(createPaymentIntentMutation.data.paymentIntentId);
    }
  }, [createPaymentIntentMutation.data]);

  // Handle payment confirmation
  const handlePaymentSuccess = async () => {
    if (!paymentIntentId || !booking) {
      return;
    }

    try {
      await confirmPaymentMutation.mutateAsync({
        bookingId: booking.id,
        paymentIntentId,
      });
    } catch (error) {
      logger.error('Payment confirmation failed', error as Error);
    }
  };

  const handlePaymentError = (error: Error) => {
    logger.error('Payment error', error);
  };

  const handleCancel = async () => {
    if (confirm('Are you sure you want to cancel this payment? Your booking will be cancelled.')) {
      if (booking) {
        cancelPaymentMutation.mutate({ bookingId: booking.id, reason: 'User cancellation' });
      }
    }
  };

  if (bookingLoading || createPaymentIntentMutation.isPending) {
    return (
      <AuthGuard>
        <PermissionGuard permission="payments.create">
          <BaseLayout>
            <div className="max-w-4xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
              <CardSkeleton />
            </div>
          </BaseLayout>
        </PermissionGuard>
      </AuthGuard>
    );
  }

  if (bookingError || !booking) {
    return (
      <AuthGuard>
        <PermissionGuard permission="payments.create">
          <BaseLayout>
            <div className="max-w-4xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
              <div className="bg-red-50 border border-red-200 rounded-md p-4">
                <h3 className="text-sm font-medium text-red-800">Booking not found</h3>
                <p className="mt-2 text-sm text-red-700">
                  {(bookingError as Error)?.message || 'The booking you are looking for does not exist.'}
                </p>
                <Link href="/bookings" className="mt-4 inline-block text-sm text-red-800 hover:text-red-900">
                  ← Back to My Bookings
                </Link>
              </div>
            </div>
          </BaseLayout>
        </PermissionGuard>
      </AuthGuard>
    );
  }

  // Check booking status
  if (booking.status !== BookingStatus.Reserved) {
    return (
      <AuthGuard>
        <PermissionGuard permission="payments.create">
          <BaseLayout>
            <div className="max-w-4xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
              <div className="bg-yellow-50 border border-yellow-200 rounded-md p-4">
                <h3 className="text-sm font-medium text-yellow-800">Invalid booking status</h3>
                <p className="mt-2 text-sm text-yellow-700">
                  {booking.status === BookingStatus.Confirmed
                    ? 'This booking has already been confirmed.'
                    : booking.status === BookingStatus.Cancelled
                    ? 'This booking has been cancelled.'
                    : 'This booking is not ready for payment.'}
                </p>
                <Link
                  href={`/bookings/${bookingId}/confirm`}
                  className="mt-4 inline-block text-sm text-yellow-800 hover:text-yellow-900"
                >
                  ← Back to Booking Details
                </Link>
              </div>
            </div>
          </BaseLayout>
        </PermissionGuard>
      </AuthGuard>
    );
  }

  const error = createPaymentIntentMutation.error || confirmPaymentMutation.error;

  return (
    <AuthGuard>
      <PermissionGuard permission="payments.create">
        <BaseLayout>
          <div className="max-w-4xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
            <Link
              href={`/bookings/${bookingId}/confirm`}
              className="text-sm text-blue-600 hover:text-blue-800 mb-4 inline-block"
            >
              ← Back to Booking
            </Link>

            <div className="mb-6">
              <h1 className="text-3xl font-bold text-gray-900">Complete Payment</h1>
              <p className="mt-2 text-gray-600">Booking ID: {bookingId}</p>
            </div>

            {/* Error Banner */}
            {error && (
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
                    <h3 className="text-sm font-medium text-red-800">Payment error</h3>
                    <div className="mt-2 text-sm text-red-700">
                      <p>{(error as Error)?.message || 'An error occurred during payment processing.'}</p>
                    </div>
                  </div>
                </div>
              </div>
            )}

            <div className="grid grid-cols-1 lg:grid-cols-3 gap-8">
              {/* Payment Form */}
              <div className="lg:col-span-2">
                <div className="bg-white rounded-lg shadow-md p-6">
                  {clientSecret ? (
                    <Elements stripe={stripePromise} options={{ clientSecret }}>
                      <StripePaymentForm
                        clientSecret={clientSecret}
                        onSuccess={handlePaymentSuccess}
                        onError={handlePaymentError}
                        onCancel={handleCancel}
                      />
                    </Elements>
                  ) : (
                    <div className="text-center py-8">
                      <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-gray-900 mx-auto"></div>
                      <p className="mt-4 text-gray-600">Preparing payment form...</p>
                    </div>
                  )}
                </div>
              </div>

              {/* Payment Summary */}
              <div className="lg:col-span-1">
                <div className="sticky top-4">
                  <PaymentSummary booking={booking} />
                </div>
              </div>
            </div>
          </div>
        </BaseLayout>
      </PermissionGuard>
    </AuthGuard>
  );
}


