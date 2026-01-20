namespace Events.Domain.ValueObjects;

/// <summary>
/// Event schedule with timezone support
/// </summary>
public class EventSchedule
{
    public DateTime StartDateTime { get; private set; } // UTC
    public DateTime EndDateTime { get; private set; } // UTC
    public string Timezone { get; private set; } = null!; // IANA timezone string

    private EventSchedule() { } // EF Core

    public EventSchedule(DateTime startDateTime, DateTime endDateTime, string timezone)
    {
        if (endDateTime <= startDateTime)
            throw new ArgumentException("End date must be after start date.", nameof(endDateTime));

        if (string.IsNullOrWhiteSpace(timezone))
            throw new ArgumentException("Timezone cannot be null or empty.", nameof(timezone));

        StartDateTime = startDateTime.ToUniversalTime();
        EndDateTime = endDateTime.ToUniversalTime();
        Timezone = timezone;
    }

    public DateTime GetLocalStartTime()
    {
        var timeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById(Timezone);
        return TimeZoneInfo.ConvertTimeFromUtc(StartDateTime, timeZoneInfo);
    }

    public DateTime GetLocalEndTime()
    {
        var timeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById(Timezone);
        return TimeZoneInfo.ConvertTimeFromUtc(EndDateTime, timeZoneInfo);
    }

    public bool IsPast()
    {
        return EndDateTime < DateTime.UtcNow;
    }

    public bool IsUpcoming()
    {
        return StartDateTime > DateTime.UtcNow;
    }

    public bool IsOngoing()
    {
        var now = DateTime.UtcNow;
        return StartDateTime <= now && now <= EndDateTime;
    }
}


