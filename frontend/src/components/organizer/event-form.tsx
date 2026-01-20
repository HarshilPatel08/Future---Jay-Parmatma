'use client';

import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { CreateEventRequestSchema, CreateEventRequest, UpdateEventRequest } from '@/types/organizer-events';
import { EventCategory, LocationType } from '@/types/events';
import { FormInput } from '../forms/form-input';
import { FormButton } from '../forms/form-button';
import { Event } from '@/types/events';

interface EventFormProps {
  event?: Event;
  onSubmit: (data: CreateEventRequest | UpdateEventRequest) => void;
  isLoading?: boolean;
  onCancel?: () => void;
}

export function EventForm({ event, onSubmit, isLoading, onCancel }: EventFormProps) {
  const {
    register,
    handleSubmit,
    watch,
    formState: { errors },
  } = useForm<CreateEventRequest>({
    resolver: zodResolver(CreateEventRequestSchema),
    defaultValues: event ? {
      title: event.title,
      description: event.description,
      category: event.category,
      location: event.location,
      schedule: {
        startDateTime: new Date(event.schedule.startDateTime).toISOString().slice(0, 16),
        endDateTime: new Date(event.schedule.endDateTime).toISOString().slice(0, 16),
        timezone: event.schedule.timezone,
      },
      maximumAttendees: event.maximumAttendees,
      price: event.price,
      tags: event.tags,
    } : undefined,
  });

  const locationType = watch('location.type');

  const handleFormSubmit = (data: CreateEventRequest) => {
    // Convert datetime-local to ISO string
    const formattedData = {
      ...data,
      schedule: {
        startDateTime: new Date(data.schedule.startDateTime).toISOString(),
        endDateTime: new Date(data.schedule.endDateTime).toISOString(),
        timezone: data.schedule.timezone,
      },
    };
    onSubmit(formattedData);
  };

  return (
    <form onSubmit={handleSubmit(handleFormSubmit)} className="space-y-6">
      {/* Basic Information */}
      <div className="bg-white rounded-lg shadow p-6 space-y-4">
        <h2 className="text-lg font-semibold text-gray-900">Basic Information</h2>
        
        <FormInput
          {...register('title')}
          label="Event Title"
          required
          error={errors.title?.message}
          placeholder="Enter event title"
        />

        <div>
          <label htmlFor="description" className="block text-sm font-medium text-gray-700 mb-1">
            Description <span className="text-red-500">*</span>
          </label>
          <textarea
            {...register('description')}
            id="description"
            rows={6}
            className={`block w-full px-3 py-2 border ${
              errors.description ? 'border-red-300' : 'border-gray-300'
            } rounded-md shadow-sm placeholder-gray-400 focus:outline-none focus:ring-blue-500 focus:border-blue-500 sm:text-sm`}
            placeholder="Enter event description"
            aria-invalid={errors.description ? 'true' : 'false'}
            aria-describedby={errors.description ? 'description-error' : undefined}
          />
          {errors.description && (
            <p id="description-error" className="mt-1 text-sm text-red-600" role="alert">
              {errors.description.message}
            </p>
          )}
        </div>

        <div>
          <label htmlFor="category" className="block text-sm font-medium text-gray-700 mb-1">
            Category <span className="text-red-500">*</span>
          </label>
          <select
            {...register('category', { valueAsNumber: true })}
            id="category"
            className={`block w-full px-3 py-2 border ${
              errors.category ? 'border-red-300' : 'border-gray-300'
            } rounded-md shadow-sm focus:outline-none focus:ring-blue-500 focus:border-blue-500 sm:text-sm`}
            aria-invalid={errors.category ? 'true' : 'false'}
          >
            {Object.entries(EventCategory).filter(([key]) => isNaN(Number(key))).map(([key, value]) => (
              <option key={key} value={value}>
                {key}
              </option>
            ))}
          </select>
          {errors.category && (
            <p className="mt-1 text-sm text-red-600" role="alert">
              {errors.category.message}
            </p>
          )}
        </div>
      </div>

      {/* Schedule */}
      <div className="bg-white rounded-lg shadow p-6 space-y-4">
        <h2 className="text-lg font-semibold text-gray-900">Schedule</h2>
        
        <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
          <div>
            <label htmlFor="startDateTime" className="block text-sm font-medium text-gray-700 mb-1">
              Start Date & Time <span className="text-red-500">*</span>
            </label>
            <input
              {...register('schedule.startDateTime')}
              id="startDateTime"
              type="datetime-local"
              className={`block w-full px-3 py-2 border ${
                errors.schedule?.startDateTime ? 'border-red-300' : 'border-gray-300'
              } rounded-md shadow-sm focus:outline-none focus:ring-blue-500 focus:border-blue-500 sm:text-sm`}
              aria-invalid={errors.schedule?.startDateTime ? 'true' : 'false'}
            />
            {errors.schedule?.startDateTime && (
              <p className="mt-1 text-sm text-red-600" role="alert">
                {errors.schedule.startDateTime.message}
              </p>
            )}
          </div>

          <div>
            <label htmlFor="endDateTime" className="block text-sm font-medium text-gray-700 mb-1">
              End Date & Time <span className="text-red-500">*</span>
            </label>
            <input
              {...register('schedule.endDateTime')}
              id="endDateTime"
              type="datetime-local"
              className={`block w-full px-3 py-2 border ${
                errors.schedule?.endDateTime ? 'border-red-300' : 'border-gray-300'
              } rounded-md shadow-sm focus:outline-none focus:ring-blue-500 focus:border-blue-500 sm:text-sm`}
              aria-invalid={errors.schedule?.endDateTime ? 'true' : 'false'}
            />
            {errors.schedule?.endDateTime && (
              <p className="mt-1 text-sm text-red-600" role="alert">
                {errors.schedule.endDateTime.message}
              </p>
            )}
          </div>
        </div>

        <FormInput
          {...register('schedule.timezone')}
          label="Timezone"
          required
          error={errors.schedule?.timezone?.message}
          placeholder="e.g., America/New_York"
        />
      </div>

      {/* Location */}
      <div className="bg-white rounded-lg shadow p-6 space-y-4">
        <h2 className="text-lg font-semibold text-gray-900">Location</h2>
        
        <div>
          <label htmlFor="locationType" className="block text-sm font-medium text-gray-700 mb-1">
            Location Type <span className="text-red-500">*</span>
          </label>
          <select
            {...register('location.type', { valueAsNumber: true })}
            id="locationType"
            className="block w-full px-3 py-2 border border-gray-300 rounded-md shadow-sm focus:outline-none focus:ring-blue-500 focus:border-blue-500 sm:text-sm"
          >
            {Object.entries(LocationType).filter(([key]) => isNaN(Number(key))).map(([key, value]) => (
              <option key={key} value={value}>
                {key}
              </option>
            ))}
          </select>
        </div>

        {locationType === LocationType.Online || locationType === LocationType.Hybrid ? (
          <>
            <FormInput
              {...register('location.onlineUrl')}
              label="Online URL"
              type="url"
              error={errors.location?.onlineUrl?.message}
              placeholder="https://..."
            />
            <FormInput
              {...register('location.platformName')}
              label="Platform Name"
              error={errors.location?.platformName?.message}
              placeholder="e.g., Zoom, Microsoft Teams"
            />
          </>
        ) : null}

        {locationType === LocationType.Offline || locationType === LocationType.Hybrid ? (
          <>
            <FormInput
              {...register('location.venueName')}
              label="Venue Name"
              error={errors.location?.venueName?.message}
            />
            <FormInput
              {...register('location.address')}
              label="Address"
              error={errors.location?.address?.message}
            />
            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
              <FormInput
                {...register('location.city')}
                label="City"
                error={errors.location?.city?.message}
              />
              <FormInput
                {...register('location.state')}
                label="State/Province"
                error={errors.location?.state?.message}
              />
            </div>
            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
              <FormInput
                {...register('location.postalCode')}
                label="Postal Code"
                error={errors.location?.postalCode?.message}
              />
              <FormInput
                {...register('location.country')}
                label="Country"
                error={errors.location?.country?.message}
              />
            </div>
          </>
        ) : null}
      </div>

      {/* Capacity & Pricing */}
      <div className="bg-white rounded-lg shadow p-6 space-y-4">
        <h2 className="text-lg font-semibold text-gray-900">Capacity & Pricing</h2>
        
        <FormInput
          {...register('maximumAttendees', { valueAsNumber: true })}
          label="Maximum Attendees"
          type="number"
          required
          error={errors.maximumAttendees?.message}
          min={1}
        />

        <FormInput
          {...register('price', { valueAsNumber: true })}
          label="Price per Ticket (USD)"
          type="number"
          step="0.01"
          required
          error={errors.price?.message}
          min={0}
        />
      </div>

      {/* Actions */}
      <div className="flex gap-4">
        <FormButton isLoading={isLoading}>
          {event ? 'Update Event' : 'Create Event'}
        </FormButton>
        {onCancel && (
          <button
            type="button"
            onClick={onCancel}
            className="px-6 py-3 border border-gray-300 text-base font-medium rounded-md text-gray-700 bg-white hover:bg-gray-50 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-blue-500"
          >
            Cancel
          </button>
        )}
      </div>
    </form>
  );
}

