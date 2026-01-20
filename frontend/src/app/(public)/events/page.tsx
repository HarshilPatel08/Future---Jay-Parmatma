'use client';

import { useState, useEffect, useCallback } from 'react';
import { useSearchParams, useRouter } from 'next/navigation';
import { usePublicEvents } from '@/hooks/events/use-public-events';
import { EventList } from '@/components/events/event-list';
import { EventFilters } from '@/components/events/event-filters';
import { Pagination } from '@/components/events/pagination';
import { EventFilters as EventFiltersType, EventCategory, EventQueryParams } from '@/types/events';
import { BaseLayout } from '@/components/layouts/base-layout';
import { logger } from '@/lib/logging/logger';

export default function EventsPage() {
  const router = useRouter();
  const searchParams = useSearchParams();
  
  // Parse query params
  const page = parseInt(searchParams.get('page') || '1', 10);
  const pageSize = parseInt(searchParams.get('pageSize') || '20', 10);
  const searchTerm = searchParams.get('searchTerm') || undefined;
  const city = searchParams.get('city') || undefined;
  const category = searchParams.get('category') ? parseInt(searchParams.get('category')!, 10) as EventCategory : undefined;
  const startDate = searchParams.get('startDate') || undefined;
  const endDate = searchParams.get('endDate') || undefined;

  // Initialize filters from URL
  const [filters, setFilters] = useState<EventFiltersType>({
    searchTerm,
    city,
    category,
    startDate: startDate ? new Date(startDate) : undefined,
    endDate: endDate ? new Date(endDate) : undefined,
  });

  // Build query params
  const queryParams: EventQueryParams = {
    page,
    pageSize,
    searchTerm: filters.searchTerm,
    city: filters.city,
    category: filters.category?.toString(),
    startDate: filters.startDate?.toISOString(),
    endDate: filters.endDate?.toISOString(),
  };

  const { data, isLoading, error } = usePublicEvents(queryParams);

  // Update URL when filters change
  const updateUrl = useCallback((newFilters: EventFiltersType, newPage: number = 1) => {
    const params = new URLSearchParams();
    
    if (newPage > 1) params.set('page', newPage.toString());
    if (newFilters.searchTerm) params.set('searchTerm', newFilters.searchTerm);
    if (newFilters.city) params.set('city', newFilters.city);
    if (newFilters.category) params.set('category', newFilters.category.toString());
    if (newFilters.startDate) params.set('startDate', newFilters.startDate.toISOString().split('T')[0]);
    if (newFilters.endDate) params.set('endDate', newFilters.endDate.toISOString().split('T')[0]);

    const queryString = params.toString();
    router.push(`/events${queryString ? `?${queryString}` : ''}`, { scroll: false });
  }, [router]);

  const handleFiltersChange = useCallback((newFilters: EventFiltersType) => {
    setFilters(newFilters);
    updateUrl(newFilters, 1); // Reset to page 1 when filters change
  }, [updateUrl]);

  const handlePageChange = useCallback((newPage: number) => {
    updateUrl(filters, newPage);
    window.scrollTo({ top: 0, behavior: 'smooth' });
  }, [filters, updateUrl]);

  useEffect(() => {
    if (error) {
      logger.error('Error loading events', error as Error);
    }
  }, [error]);

  return (
    <BaseLayout>
      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
        <div className="mb-8">
          <h1 className="text-3xl font-bold text-gray-900">Discover Events</h1>
          <p className="mt-2 text-gray-600">Find your next great experience</p>
        </div>

        <EventFilters filters={filters} onFiltersChange={handleFiltersChange} />

        {error && (
          <div className="bg-red-50 border border-red-200 rounded-md p-4 mb-6">
            <div className="flex">
              <div className="flex-shrink-0">
                <svg className="h-5 w-5 text-red-400" viewBox="0 0 20 20" fill="currentColor">
                  <path
                    fillRule="evenodd"
                    d="M10 18a8 8 0 100-16 8 8 0 000 16zM8.707 7.293a1 1 0 00-1.414 1.414L8.586 10l-1.293 1.293a1 1 0 101.414 1.414L10 11.414l1.293 1.293a1 1 0 001.414-1.414L11.414 10l1.293-1.293a1 1 0 00-1.414-1.414L10 8.586 8.707 7.293z"
                    clipRule="evenodd"
                  />
                </svg>
              </div>
              <div className="ml-3">
                <h3 className="text-sm font-medium text-red-800">Error loading events</h3>
                <div className="mt-2 text-sm text-red-700">
                  <p>{(error as Error).message || 'An error occurred while loading events. Please try again.'}</p>
                </div>
              </div>
            </div>
          </div>
        )}

        <EventList events={data?.data || []} isLoading={isLoading} />

        {data?.pagination && (
          <Pagination pagination={data.pagination} onPageChange={handlePageChange} />
        )}
      </div>
    </BaseLayout>
  );
}


