import { apiClient } from './client';
import { Event, EventListItem, PagedEventListResult, EventQueryParams } from '@/types/events';
import { PagedEventListResultSchema, EventSchema } from '@/types/events';
import { logger } from '../logging/logger';

export const eventsApi = {
  /**
   * Get paginated list of public events
   */
  async getPublicEvents(params: EventQueryParams = {}): Promise<PagedEventListResult> {
    try {
      const queryParams = new URLSearchParams();
      
      if (params.page) queryParams.append('page', params.page.toString());
      if (params.pageSize) queryParams.append('pageSize', params.pageSize.toString());
      if (params.startDate) queryParams.append('startDate', params.startDate);
      if (params.endDate) queryParams.append('endDate', params.endDate);
      if (params.city) queryParams.append('city', params.city);
      if (params.category) queryParams.append('category', params.category.toString());
      if (params.searchTerm) queryParams.append('searchTerm', params.searchTerm);

      const queryString = queryParams.toString();
      const url = `/api/events${queryString ? `?${queryString}` : ''}`;

      logger.debug('Fetching public events', { params });
      const response = await apiClient.get<PagedEventListResult>(url);
      
      // Validate response with Zod
      const validated = PagedEventListResultSchema.parse(response);
      return validated;
    } catch (error) {
      logger.error('Error fetching public events', error as Error, { params });
      throw error;
    }
  },

  /**
   * Get public event by ID
   */
  async getPublicEvent(eventId: string): Promise<Event> {
    try {
      logger.debug('Fetching public event', { eventId });
      const response = await apiClient.get<Event>(`/api/events/${eventId}`);
      
      // Validate response with Zod
      const validated = EventSchema.parse(response);
      return validated;
    } catch (error) {
      logger.error('Error fetching public event', error as Error, { eventId });
      throw error;
    }
  },
};
