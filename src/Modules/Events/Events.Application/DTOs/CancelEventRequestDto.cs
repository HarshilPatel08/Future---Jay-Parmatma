namespace Events.Application.DTOs;

public class CancelEventRequestDto
{
    public Guid EventId { get; set; }
    public string Reason { get; set; } = null!;
}


