using Auth.Application.DTOs;
using MediatR;
using SharedKernel.Common;

namespace Auth.Application.Commands.Login;

public class LoginCommand : IRequest<Result<LoginResponseDto>>
{
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!;
}


