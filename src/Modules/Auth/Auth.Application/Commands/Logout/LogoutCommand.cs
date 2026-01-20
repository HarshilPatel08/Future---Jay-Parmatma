using MediatR;
using SharedKernel.Common;

namespace Auth.Application.Commands.Logout;

public class LogoutCommand : IRequest<Result>
{
    public string RefreshToken { get; set; } = null!;
}


