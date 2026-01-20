import { apiClient } from './client';
import {
  Event,
  EventListItem,
  EventStatus,
  CreateEventRequest,
  UpdateEventRequest,
} from '@/types/events';
import {
  EventSchema,
  EventListItemSchema,
  PagedEventListResultSchema,
} from '@/types/events';
import { logger } from '../logging/logger';

export const organizerEventsApi = {
  /**
   * Get organizer's events (paginated)
   */
  async getOrganizerEvents(params?: {
    status?: EventStatus;
    page?: number;
    pageSize?: number;
  }): Promise<any> {
    try {
      const queryParams = new URLSearchParams();
      if (params?.status !== undefined) queryParams.append('status', params.status.toString());
      if (params?.page) queryParams.append('page', params.page.toString());
      if (params?.pageSize) queryParams.append('pageSize', params.pageSize.toString());

      logger.debug('Fetching organizer events', { params });
      const response = await apiClient.get<any>(`/api/organizer/events?${queryParams.toString()}`);
      
      // Validate response with Zod
      const validated = PagedEventListResultSchema.parse(response);
      return validated;
    } catch (error) {
      logger.error('Error fetching organizer events', error as Error);
      throw error;
    }
  },

  /**
   * Get organizer's event by ID
   */
  async getOrganizerEvent(eventId: string): Promise<Event> {
    try {
      logger.debug('Fetching organizer event', { eventId });
      const response = await apiClient.get<Event>(`/api/organizer/events/${eventId}`);
      
      // Validate response with Zod
      const validated = EventSchema.parse(response);
      return validated;
    } catch (error) {
      logger.error('Error fetching organizer event', error as Error, { eventId });
      throw error;
    }
  },

  /**
   * Create a new event
   */
  async createEvent(request: CreateEventRequest): Promise<Event> {
    try {
      logger.debug('Creating event', { title: request.title });
      const response = await apiClient.post<Event>('/api/organizer/events', request);
      
      // Validate response with Zod
      const validated = EventSchema.parse(response);
      return validated;
    } catch (error) {
      logger.error('Error creating event', error as Error);
      throw error;
    }
  },

  /**
   * Update an event
   */
  async updateEvent(eventId: string, request: UpdateEventRequest): Promise<Event> {
    try {
      logger.debug('Updating event', { eventId });
      const response = await apiClient.put<Event>(`/api/organizer/events/${eventId}`, request);
      
      // Validate response with Zod
      const validated = EventSchema.parse(response);
      return validated;
    } catch (error) {
      logger.error('Error updating event', error as Error, { eventId });
      throw error;
    }
  },

  /**
   * Submit event for approval
   */
  async submitEventForApproval(eventId: string): Promise<Event> {
    try {
      logger.debug('Submitting event for approval', { eventId });
      const response = await apiClient.post<Event>(`/api/organizer/events/${eventId}/submit`, {});
      
      // Validate response with Zod
      const validated = EventSchema.parse(response);
      return validated;
    } catch (error) {
      logger.error('Error submitting event for approval', error as Error, { eventId });
      throw error;
    }
  },

  /**
   * Cancel an event
   */
  async cancelEvent(eventId: string, reason: string): Promise<Event> {
    try {
      logger.debug('Cancelling event', { eventId, reason });
      const response = await apiClient.post<Event>(`/api/organizer/events/${eventId}/cancel`, { reason });
      
      // Validate response with Zod
      const validated = EventSchema.parse(response);
      return validated;
    } catch (error) {
      logger.error('Error cancelling event', error as Error, { eventId });
      throw error;
    }
  },
};


