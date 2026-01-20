import { apiClient } from './client';
import {
  Booking,
  CreateBookingRequest,
  CreateBookingResponse,
  CancelBookingRequest,
} from '@/types/bookings';
import {
  BookingSchema,
  CreateBookingResponseSchema,
} from '@/types/bookings';
import { logger } from '../logging/logger';

export const bookingsApi = {
  /**
   * Create a new booking
   */
  async createBooking(request: CreateBookingRequest): Promise<CreateBookingResponse> {
    try {
      logger.debug('Creating booking', { eventId: request.eventId, seatCount: request.seats.length });
      const response = await apiClient.post<CreateBookingResponse>('/api/bookings', request);
      
      // Validate response with Zod
      const validated = CreateBookingResponseSchema.parse(response);
      return validated;
    } catch (error) {
      logger.error('Error creating booking', error as Error, { eventId: request.eventId });
      throw error;
    }
  },

  /**
   * Get booking by ID
   */
  async getBooking(bookingId: string): Promise<Booking> {
    try {
      logger.debug('Fetching booking', { bookingId });
      const response = await apiClient.get<Booking>(`/api/bookings/${bookingId}`);
      
      // Validate response with Zod
      const validated = BookingSchema.parse(response);
      return validated;
    } catch (error) {
      logger.error('Error fetching booking', error as Error, { bookingId });
      throw error;
    }
  },

  /**
   * Get user's bookings (paginated)
   */
  async getUserBookings(params?: {
    status?: number;
    page?: number;
    pageSize?: number;
  }): Promise<any> {
    try {
      const queryParams = new URLSearchParams();
      if (params?.status !== undefined) queryParams.append('status', params.status.toString());
      if (params?.page) queryParams.append('page', params.page.toString());
      if (params?.pageSize) queryParams.append('pageSize', params.pageSize.toString());

      logger.debug('Fetching user bookings', { params });
      const response = await apiClient.get<any>(`/api/bookings?${queryParams.toString()}`);
      return response;
    } catch (error) {
      logger.error('Error fetching user bookings', error as Error);
      throw error;
    }
  },

  /**
   * Get event bookings (for organizers)
   */
  async getEventBookings(eventId: string, params?: {
    status?: number;
    page?: number;
    pageSize?: number;
  }): Promise<any> {
    try {
      const queryParams = new URLSearchParams();
      if (params?.status !== undefined) queryParams.append('status', params.status.toString());
      if (params?.page) queryParams.append('page', params.page.toString());
      if (params?.pageSize) queryParams.append('pageSize', params.pageSize.toString());

      logger.debug('Fetching event bookings', { eventId, params });
      const response = await apiClient.get<any>(`/api/events/${eventId}/bookings?${queryParams.toString()}`);
      return response;
    } catch (error) {
      logger.error('Error fetching event bookings', error as Error, { eventId });
      throw error;
    }
  },

  /**
   * Cancel a booking
   */
  async cancelBooking(bookingId: string, reason?: string): Promise<Booking> {
    try {
      logger.debug('Cancelling booking', { bookingId, reason });
      const request: CancelBookingRequest = reason ? { reason } : {};
      const response = await apiClient.post<Booking>(`/api/bookings/${bookingId}/cancel`, request);
      
      // Validate response with Zod
      const validated = BookingSchema.parse(response);
      return validated;
    } catch (error) {
      logger.error('Error cancelling booking', error as Error, { bookingId });
      throw error;
    }
  },
};

