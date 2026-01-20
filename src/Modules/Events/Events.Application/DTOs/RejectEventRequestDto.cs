namespace Events.Application.DTOs;

public class RejectEventRequestDto
{
    public Guid EventId { get; set; }
    public string Reason { get; set; } = null!;
}


