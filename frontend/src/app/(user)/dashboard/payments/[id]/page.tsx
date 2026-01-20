'use client';

import { use } from 'react';
import { useRouter } from 'next/navigation';
import { AuthGuard } from '@/components/guards/auth-guard';
import { PermissionGuard } from '@/components/guards/permission-guard';
import { BaseLayout } from '@/components/layouts/base-layout';
import { StatusBadge } from '@/components/dashboard/status-badge';
import { paymentsApi } from '@/lib/api/payments-api';
import { useQuery } from '@tanstack/react-query';
import { PaymentStatus, PaymentProvider } from '@/types/payments';
import { format } from 'date-fns';
import Link from 'next/link';
import { CardSkeleton } from '@/components/loading/skeleton';

interface PaymentDetailsPageProps {
  params: Promise<{ id: string }>;
}

export default function PaymentDetailsPage({ params }: PaymentDetailsPageProps) {
  const { id: paymentId } = use(params);
  const router = useRouter();
  
  const { data: payment, isLoading, error } = useQuery({
    queryKey: ['payments', paymentId],
    queryFn: () => paymentsApi.getPayment(paymentId),
    enabled: !!paymentId,
  });

  if (isLoading) {
    return (
      <AuthGuard>
        <PermissionGuard permission="payments.read.own">
          <BaseLayout>
            <div className="max-w-4xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
              <CardSkeleton />
            </div>
          </BaseLayout>
        </PermissionGuard>
      </AuthGuard>
    );
  }

  if (error || !payment) {
    return (
      <AuthGuard>
        <PermissionGuard permission="payments.read.own">
          <BaseLayout>
            <div className="max-w-4xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
              <div className="bg-red-50 border border-red-200 rounded-md p-4">
                <h3 className="text-sm font-medium text-red-800">Payment not found</h3>
                <p className="mt-2 text-sm text-red-700">
                  {(error as Error)?.message || 'The payment you are looking for does not exist.'}
                </p>
                <Link href="/dashboard/payments" className="mt-4 inline-block text-sm text-red-800 hover:text-red-900">
                  ← Back to Payments
                </Link>
              </div>
            </div>
          </BaseLayout>
        </PermissionGuard>
      </AuthGuard>
    );
  }

  const canRefund = payment.status === PaymentStatus.Completed && !payment.refundedAt;

  return (
    <AuthGuard>
      <PermissionGuard permission="payments.read.own">
        <BaseLayout>
          <div className="max-w-4xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
            <Link
              href="/dashboard/payments"
              className="text-sm text-blue-600 hover:text-blue-800 mb-4 inline-block"
            >
              ← Back to Payments
            </Link>

            <div className="bg-white rounded-lg shadow-lg overflow-hidden">
              {/* Header */}
              <div className="bg-gradient-to-r from-green-600 to-green-800 px-6 py-8 text-white">
                <div className="flex items-center justify-between">
                  <div>
                    <h1 className="text-3xl font-bold mb-2">Payment Details</h1>
                    <p className="text-green-100">Payment ID: {payment.id}</p>
                  </div>
                  <StatusBadge status={payment.status} type="payment" />
                </div>
              </div>

              {/* Content */}
              <div className="px-6 py-8 space-y-6">
                {/* Payment Details */}
                <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
                  <div>
                    <h3 className="text-sm font-medium text-gray-500 mb-2">Amount</h3>
                    <p className="text-2xl font-bold text-gray-900">
                      {payment.amount.currency} ${payment.amount.amount.toFixed(2)}
                    </p>
                  </div>

                  <div>
                    <h3 className="text-sm font-medium text-gray-500 mb-2">Provider</h3>
                    <p className="text-gray-900">
                      {payment.provider !== undefined ? PaymentProvider[payment.provider] : 'N/A'}
                    </p>
                  </div>

                  <div>
                    <h3 className="text-sm font-medium text-gray-500 mb-2">Booking</h3>
                    <p className="text-gray-900">
                      <Link
                        href={`/dashboard/bookings/${payment.bookingId}`}
                        className="text-blue-600 hover:text-blue-800"
                      >
                        View Booking →
                      </Link>
                    </p>
                  </div>

                  {payment.paymentIntentId && (
                    <div>
                      <h3 className="text-sm font-medium text-gray-500 mb-2">Payment Intent ID</h3>
                      <p className="text-sm text-gray-900 font-mono">{payment.paymentIntentId}</p>
                    </div>
                  )}
                </div>

                {/* Status Timeline */}
                <div>
                  <h2 className="text-lg font-semibold text-gray-900 mb-4">Status Timeline</h2>
                  <div className="space-y-3">
                    <div className="flex items-center gap-3">
                      <div className={`w-2 h-2 rounded-full ${
                        payment.createdAt ? 'bg-blue-500' : 'bg-gray-300'
                      }`} />
                      <span className="text-sm text-gray-600">
                        Created {payment.createdAt ? format(new Date(payment.createdAt), 'MMM d, yyyy h:mm a') : 'N/A'}
                      </span>
                    </div>
                    {payment.completedAt && (
                      <div className="flex items-center gap-3">
                        <div className={`w-2 h-2 rounded-full ${
                          payment.status === PaymentStatus.Completed ? 'bg-green-500' : 'bg-gray-300'
                        }`} />
                        <span className="text-sm text-gray-600">
                          Completed {format(new Date(payment.completedAt), 'MMM d, yyyy h:mm a')}
                        </span>
                      </div>
                    )}
                    {payment.failedAt && (
                      <div className="flex items-center gap-3">
                        <div className="w-2 h-2 rounded-full bg-red-500" />
                        <span className="text-sm text-gray-600">
                          Failed {format(new Date(payment.failedAt), 'MMM d, yyyy h:mm a')}
                        </span>
                        {payment.failureReason && (
                          <span className="text-sm text-red-600">({payment.failureReason})</span>
                        )}
                      </div>
                    )}
                    {payment.refundedAt && (
                      <div className="flex items-center gap-3">
                        <div className="w-2 h-2 rounded-full bg-blue-500" />
                        <span className="text-sm text-gray-600">
                          Refunded {format(new Date(payment.refundedAt), 'MMM d, yyyy h:mm a')}
                        </span>
                      </div>
                    )}
                  </div>
                </div>

                {/* Actions */}
                {canRefund && (
                  <div className="border-t border-gray-200 pt-6">
                    <PermissionGuard permission="payments.refund.request">
                      <button
                        onClick={() => {
                          // TODO: Implement refund request
                          alert('Refund request functionality coming soon');
                        }}
                        className="inline-flex justify-center items-center px-6 py-3 border border-gray-300 text-base font-medium rounded-md text-gray-700 bg-white hover:bg-gray-50 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-blue-500"
                      >
                        Request Refund
                      </button>
                    </PermissionGuard>
                  </div>
                )}
              </div>
            </div>
          </div>
        </BaseLayout>
      </PermissionGuard>
    </AuthGuard>
  );
}


