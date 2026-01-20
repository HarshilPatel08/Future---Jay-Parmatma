using Events.Application.DTOs;
using Events.Domain.Entities;
using Events.Domain.Enums;
using Events.Domain.ValueObjects;

namespace Events.Application.Mappings;

public static class EventMapper
{
    public static EventDto ToDto(Event eventEntity)
    {
        return new EventDto
        {
            Id = eventEntity.Id,
            Title = eventEntity.Title,
            Description = eventEntity.Description,
            Category = eventEntity.Category,
            Tags = eventEntity.Tags,
            OrganizerId = eventEntity.OrganizerId,
            Location = ToLocationDto(eventEntity.Location),
            Schedule = ToScheduleDto(eventEntity.Schedule),
            Status = eventEntity.Status,
            MaximumAttendees = eventEntity.MaximumAttendees,
            CurrentBookings = eventEntity.CurrentBookings,
            AvailableSpots = eventEntity.GetAvailableSpots(),
            Price = eventEntity.Price,
            PublishedAt = eventEntity.PublishedAt,
            CreatedAt = eventEntity.CreatedAt,
            UpdatedAt = eventEntity.UpdatedAt
        };
    }

    public static EventListItemDto ToListItemDto(Event eventEntity)
    {
        return new EventListItemDto
        {
            Id = eventEntity.Id,
            Title = eventEntity.Title,
            Category = eventEntity.Category,
            Location = ToLocationDto(eventEntity.Location),
            Schedule = ToScheduleDto(eventEntity.Schedule),
            Status = eventEntity.Status,
            AvailableSpots = eventEntity.GetAvailableSpots(),
            Price = eventEntity.Price,
            City = eventEntity.Location.City
        };
    }

    private static LocationDto ToLocationDto(Location location)
    {
        return new LocationDto
        {
            Type = location.Type,
            OnlineUrl = location.OnlineUrl,
            PlatformName = location.PlatformName,
            Address = location.Address,
            City = location.City,
            State = location.State,
            Country = location.Country,
            PostalCode = location.PostalCode,
            VenueName = location.VenueName
        };
    }

    private static EventScheduleDto ToScheduleDto(EventSchedule schedule)
    {
        return new EventScheduleDto
        {
            StartDateTime = schedule.StartDateTime,
            EndDateTime = schedule.EndDateTime,
            Timezone = schedule.Timezone
        };
    }
}

