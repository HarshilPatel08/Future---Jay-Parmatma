using Auth.Application.DTOs;
using MediatR;
using SharedKernel.Common;

namespace Auth.Application.Commands.Register;

public class RegisterCommand : IRequest<Result<RegisterResponseDto>>
{
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!;
    public string ConfirmPassword { get; set; } = null!;
}


