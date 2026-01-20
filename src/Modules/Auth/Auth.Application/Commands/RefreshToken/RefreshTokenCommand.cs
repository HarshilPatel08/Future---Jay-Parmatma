using Auth.Application.DTOs;
using MediatR;
using SharedKernel.Common;

namespace Auth.Application.Commands.RefreshToken;

public class RefreshTokenCommand : IRequest<Result<RefreshTokenResponseDto>>
{
    public string RefreshToken { get; set; } = null!;
}


