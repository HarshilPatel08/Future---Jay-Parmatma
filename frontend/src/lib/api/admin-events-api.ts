import { apiClient } from './client';
import { Event, EventSchema, PagedEventListResultSchema } from '@/types/events';
import { logger } from '../logging/logger';

export interface ApproveEventRequest {
  adminNotes?: string;
}

export interface RejectEventRequest {
  reason: string;
}

export const adminEventsApi = {
  /**
   * Get events pending approval (paginated)
   */
  async getPendingEvents(params?: {
    page?: number;
    pageSize?: number;
  }): Promise<any> {
    try {
      const queryParams = new URLSearchParams();
      if (params?.page) queryParams.append('page', params.page.toString());
      if (params?.pageSize) queryParams.append('pageSize', params.pageSize.toString());

      logger.debug('Fetching pending events', { params });
      const response = await apiClient.get<any>(`/api/admin/events/pending?${queryParams.toString()}`);
      
      // Validate response with Zod
      const validated = PagedEventListResultSchema.parse(response);
      return validated;
    } catch (error) {
      logger.error('Error fetching pending events', error as Error);
      throw error;
    }
  },

  /**
   * Get event by ID (admin view)
   */
  async getEvent(eventId: string): Promise<Event> {
    try {
      logger.debug('Fetching event for admin', { eventId });
      // Use organizer endpoint since admin can view all events
      const response = await apiClient.get<Event>(`/api/organizer/events/${eventId}`);
      
      // Validate response with Zod
      const validated = EventSchema.parse(response);
      return validated;
    } catch (error) {
      logger.error('Error fetching event for admin', error as Error, { eventId });
      throw error;
    }
  },

  /**
   * Approve an event
   */
  async approveEvent(eventId: string, request?: ApproveEventRequest): Promise<Event> {
    try {
      logger.debug('Approving event', { eventId });
      const response = await apiClient.post<Event>(`/api/admin/events/${eventId}/approve`, request || {});
      
      // Validate response with Zod
      const validated = EventSchema.parse(response);
      return validated;
    } catch (error) {
      logger.error('Error approving event', error as Error, { eventId });
      throw error;
    }
  },

  /**
   * Reject an event
   */
  async rejectEvent(eventId: string, request: RejectEventRequest): Promise<Event> {
    try {
      logger.debug('Rejecting event', { eventId, reason: request.reason });
      const response = await apiClient.post<Event>(`/api/admin/events/${eventId}/reject`, request);
      
      // Validate response with Zod
      const validated = EventSchema.parse(response);
      return validated;
    } catch (error) {
      logger.error('Error rejecting event', error as Error, { eventId });
      throw error;
    }
  },
};


