using System.Security.Claims;

namespace Auth.Domain.Interfaces;

/// <summary>
/// Token generation interface
/// </summary>
public interface ITokenGenerator
{
    /// <summary>
    /// Generates a JWT access token
    /// </summary>
    string GenerateAccessToken(IEnumerable<Claim> claims);

    /// <summary>
    /// Generates a refresh token string
    /// </summary>
    string GenerateRefreshToken();

    /// <summary>
    /// Validates and extracts claims from a JWT token
    /// </summary>
    ClaimsPrincipal? ValidateToken(string token);
}


