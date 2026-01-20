namespace Auth.Application.DTOs;

public class RegisterResponseDto
{
    public Guid UserId { get; set; }
    public string Email { get; set; } = null!;
    public string Message { get; set; } = "Registration successful";
}


