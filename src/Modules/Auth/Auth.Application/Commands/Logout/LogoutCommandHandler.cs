using MediatR;
using SharedKernel.Common;
using SharedKernel.Interfaces;
using RefreshToken = Auth.Domain.Entities.RefreshToken;

namespace Auth.Application.Commands.Logout;

public class LogoutCommandHandler : IRequestHandler<LogoutCommand, Result>
{
    private readonly IRepository<RefreshToken> _refreshTokenRepository;
    private readonly IUnitOfWork _unitOfWork;

    public LogoutCommandHandler(
        IRepository<RefreshToken> refreshTokenRepository,
        IUnitOfWork unitOfWork)
    {
        _refreshTokenRepository = refreshTokenRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        var tokens = await _refreshTokenRepository.FindAsync(
            rt => rt.Token == request.RefreshToken,
            cancellationToken);
        
        var token = tokens.FirstOrDefault();
        
        if (token != null && token.IsActive)
        {
            token.Revoke();
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return Result.Success();
    }
}

