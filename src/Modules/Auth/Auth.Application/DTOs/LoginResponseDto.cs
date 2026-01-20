namespace Auth.Application.DTOs;

public class LoginResponseDto
{
    public string AccessToken { get; set; } = null!;
    public string RefreshToken { get; set; } = null!;
    public int ExpiresIn { get; set; } // seconds
    public UserDto User { get; set; } = null!;
}


