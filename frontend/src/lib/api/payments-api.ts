import { apiClient } from './client';
import {
  Payment,
  CreatePaymentIntentRequest,
  CreatePaymentIntentResponse,
  ConfirmPaymentRequest,
  CancelPaymentRequest,
} from '@/types/payments';
import {
  PaymentSchema,
  CreatePaymentIntentResponseSchema,
} from '@/types/payments';
import { logger } from '../logging/logger';

export const paymentsApi = {
  /**
   * Create a payment intent for a booking
   */
  async createPaymentIntent(request: CreatePaymentIntentRequest): Promise<CreatePaymentIntentResponse> {
    try {
      logger.debug('Creating payment intent', { bookingId: request.bookingId });
      const response = await apiClient.post<CreatePaymentIntentResponse>('/api/payments/intents', request);
      
      // Validate response with Zod
      const validated = CreatePaymentIntentResponseSchema.parse(response);
      return validated;
    } catch (error) {
      logger.error('Error creating payment intent', error as Error, { bookingId: request.bookingId });
      throw error;
    }
  },

  /**
   * Confirm a payment
   */
  async confirmPayment(request: ConfirmPaymentRequest): Promise<Payment> {
    try {
      logger.debug('Confirming payment', { bookingId: request.bookingId, paymentIntentId: request.paymentIntentId });
      const response = await apiClient.post<Payment>('/api/payments/confirm', request);
      
      // Validate response with Zod
      const validated = PaymentSchema.parse(response);
      return validated;
    } catch (error) {
      logger.error('Error confirming payment', error as Error, { bookingId: request.bookingId });
      throw error;
    }
  },

  /**
   * Cancel a payment for a booking
   */
  async cancelPayment(bookingId: string, reason?: string): Promise<Payment> {
    try {
      logger.debug('Cancelling payment', { bookingId, reason });
      const request: CancelPaymentRequest = reason ? { reason } : {};
      const response = await apiClient.post<Payment>(`/api/payments/bookings/${bookingId}/cancel`, request);
      
      // Validate response with Zod
      const validated = PaymentSchema.parse(response);
      return validated;
    } catch (error) {
      logger.error('Error cancelling payment', error as Error, { bookingId });
      throw error;
    }
  },

  /**
   * Get payment by ID
   */
  async getPayment(paymentId: string): Promise<Payment> {
    try {
      logger.debug('Fetching payment', { paymentId });
      const response = await apiClient.get<Payment>(`/api/payments/${paymentId}`);
      
      // Validate response with Zod
      const validated = PaymentSchema.parse(response);
      return validated;
    } catch (error) {
      logger.error('Error fetching payment', error as Error, { paymentId });
      throw error;
    }
  },

  /**
   * Get user's payments (paginated)
   */
  async getUserPayments(params?: {
    status?: number;
    page?: number;
    pageSize?: number;
  }): Promise<any> {
    try {
      const queryParams = new URLSearchParams();
      if (params?.status !== undefined) queryParams.append('status', params.status.toString());
      if (params?.page) queryParams.append('page', params.page.toString());
      if (params?.pageSize) queryParams.append('pageSize', params.pageSize.toString());

      logger.debug('Fetching user payments', { params });
      const response = await apiClient.get<any>(`/api/payments/my?${queryParams.toString()}`);
      return response;
    } catch (error) {
      logger.error('Error fetching user payments', error as Error);
      throw error;
    }
  },
};

