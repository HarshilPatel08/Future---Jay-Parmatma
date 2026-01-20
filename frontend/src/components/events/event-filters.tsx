'use client';

import { EventFilters, EventCategory } from '@/types/events';
import { useDebounce } from '@/hooks/use-debounce';
import { useState, useEffect } from 'react';

interface EventFiltersProps {
  filters: EventFilters;
  onFiltersChange: (filters: EventFilters) => void;
}

const categoryOptions: { value: EventCategory; label: string }[] = [
  { value: EventCategory.Music, label: 'Music' },
  { value: EventCategory.Sports, label: 'Sports' },
  { value: EventCategory.Conference, label: 'Conference' },
  { value: EventCategory.Workshop, label: 'Workshop' },
  { value: EventCategory.Festival, label: 'Festival' },
  { value: EventCategory.Theater, label: 'Theater' },
  { value: EventCategory.Comedy, label: 'Comedy' },
  { value: EventCategory.Networking, label: 'Networking' },
  { value: EventCategory.Other, label: 'Other' },
];

export function EventFilters({ filters, onFiltersChange }: EventFiltersProps) {
  const [searchTerm, setSearchTerm] = useState(filters.searchTerm || '');
  const debouncedSearchTerm = useDebounce(searchTerm, 500);

  useEffect(() => {
    if (debouncedSearchTerm !== filters.searchTerm) {
      onFiltersChange({ ...filters, searchTerm: debouncedSearchTerm || undefined });
    }
  }, [debouncedSearchTerm]);

  const handleCategoryChange = (category: EventCategory | '') => {
    onFiltersChange({
      ...filters,
      category: category === '' ? undefined : category,
    });
  };

  const handleCityChange = (city: string) => {
    onFiltersChange({
      ...filters,
      city: city || undefined,
    });
  };

  const handleStartDateChange = (date: string) => {
    onFiltersChange({
      ...filters,
      startDate: date ? new Date(date) : undefined,
    });
  };

  const handleEndDateChange = (date: string) => {
    onFiltersChange({
      ...filters,
      endDate: date ? new Date(date) : undefined,
    });
  };

  const clearFilters = () => {
    setSearchTerm('');
    onFiltersChange({});
  };

  return (
    <div className="bg-white p-6 rounded-lg shadow-md mb-6">
      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-4">
        {/* Search */}
        <div>
          <label htmlFor="search" className="block text-sm font-medium text-gray-700 mb-1">
            Search
          </label>
          <input
            type="text"
            id="search"
            value={searchTerm}
            onChange={(e) => setSearchTerm(e.target.value)}
            placeholder="Search events..."
            className="w-full px-3 py-2 border border-gray-300 rounded-md shadow-sm focus:outline-none focus:ring-blue-500 focus:border-blue-500"
          />
        </div>

        {/* Category */}
        <div>
          <label htmlFor="category" className="block text-sm font-medium text-gray-700 mb-1">
            Category
          </label>
          <select
            id="category"
            value={filters.category || ''}
            onChange={(e) => handleCategoryChange(e.target.value as EventCategory | '')}
            className="w-full px-3 py-2 border border-gray-300 rounded-md shadow-sm focus:outline-none focus:ring-blue-500 focus:border-blue-500"
          >
            <option value="">All Categories</option>
            {categoryOptions.map((option) => (
              <option key={option.value} value={option.value}>
                {option.label}
              </option>
            ))}
          </select>
        </div>

        {/* City */}
        <div>
          <label htmlFor="city" className="block text-sm font-medium text-gray-700 mb-1">
            City
          </label>
          <input
            type="text"
            id="city"
            value={filters.city || ''}
            onChange={(e) => handleCityChange(e.target.value)}
            placeholder="Enter city..."
            className="w-full px-3 py-2 border border-gray-300 rounded-md shadow-sm focus:outline-none focus:ring-blue-500 focus:border-blue-500"
          />
        </div>

        {/* Start Date */}
        <div>
          <label htmlFor="startDate" className="block text-sm font-medium text-gray-700 mb-1">
            Start Date
          </label>
          <input
            type="date"
            id="startDate"
            value={filters.startDate ? filters.startDate.toISOString().split('T')[0] : ''}
            onChange={(e) => handleStartDateChange(e.target.value)}
            className="w-full px-3 py-2 border border-gray-300 rounded-md shadow-sm focus:outline-none focus:ring-blue-500 focus:border-blue-500"
          />
        </div>

        {/* End Date */}
        <div>
          <label htmlFor="endDate" className="block text-sm font-medium text-gray-700 mb-1">
            End Date
          </label>
          <input
            type="date"
            id="endDate"
            value={filters.endDate ? filters.endDate.toISOString().split('T')[0] : ''}
            onChange={(e) => handleEndDateChange(e.target.value)}
            className="w-full px-3 py-2 border border-gray-300 rounded-md shadow-sm focus:outline-none focus:ring-blue-500 focus:border-blue-500"
          />
        </div>
      </div>

      {/* Clear Filters */}
      {(filters.searchTerm || filters.category || filters.city || filters.startDate || filters.endDate) && (
        <div className="mt-4">
          <button
            onClick={clearFilters}
            className="text-sm text-blue-600 hover:text-blue-800"
          >
            Clear all filters
          </button>
        </div>
      )}
    </div>
  );
}


