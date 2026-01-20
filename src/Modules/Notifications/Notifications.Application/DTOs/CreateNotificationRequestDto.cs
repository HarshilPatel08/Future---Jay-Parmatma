namespace Notifications.Application.DTOs;

public class CreateNotificationRequestDto
{
    public Guid UserId { get; set; }
    public string Type { get; set; } = null!; // "Email" or "InApp"
    public string Title { get; set; } = null!;
    public string Message { get; set; } = null!;
    public string? EmailAddress { get; set; }
    public string? RelatedEntityType { get; set; }
    public Guid? RelatedEntityId { get; set; }
}


