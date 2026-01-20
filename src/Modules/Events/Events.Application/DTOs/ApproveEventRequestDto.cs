namespace Events.Application.DTOs;

public class ApproveEventRequestDto
{
    public Guid EventId { get; set; }
    public string? AdminNotes { get; set; }
}


