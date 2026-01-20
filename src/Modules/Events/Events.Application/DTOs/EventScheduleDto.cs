namespace Events.Application.DTOs;

public class EventScheduleDto
{
    public DateTime StartDateTime { get; set; }
    public DateTime EndDateTime { get; set; }
    public string Timezone { get; set; } = null!;
}


