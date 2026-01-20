using System.Security.Claims;
using Auth.Application.DTOs;
using Auth.Domain.Entities;
using Auth.Domain.Interfaces;
using MediatR;
using SharedKernel.Common;
using SharedKernel.Interfaces;
using RefreshToken = Auth.Domain.Entities.RefreshToken;

namespace Auth.Application.Commands.RefreshToken;

public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, Result<RefreshTokenResponseDto>>
{
    private readonly IRepository<RefreshToken> _refreshTokenRepository;
    private readonly IRepository<User> _userRepository;
    private readonly IRepository<Role> _roleRepository;
    private readonly IRepository<Permission> _permissionRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITokenGenerator _tokenGenerator;
    private readonly IPermissionRegistry _permissionRegistry;

    public RefreshTokenCommandHandler(
        IRepository<RefreshToken> refreshTokenRepository,
        IRepository<User> userRepository,
        IRepository<Role> roleRepository,
        IRepository<Permission> permissionRepository,
        IUnitOfWork unitOfWork,
        ITokenGenerator tokenGenerator,
        IPermissionRegistry permissionRegistry)
    {
        _refreshTokenRepository = refreshTokenRepository;
        _userRepository = userRepository;
        _roleRepository = roleRepository;
        _permissionRepository = permissionRepository;
        _unitOfWork = unitOfWork;
        _tokenGenerator = tokenGenerator;
        _permissionRegistry = permissionRegistry;
    }

    public async Task<Result<RefreshTokenResponseDto>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        // Find refresh token
        var tokens = await _refreshTokenRepository.FindAsync(
            rt => rt.Token == request.RefreshToken,
            cancellationToken);
        
        var token = tokens.FirstOrDefault();
        
        if (token == null || !token.IsActive)
        {
            return Result.Failure<RefreshTokenResponseDto>("Invalid or expired refresh token.");
        }

        // Revoke old token
        var newRefreshToken = _tokenGenerator.GenerateRefreshToken();
        var newRefreshTokenEntity = new RefreshToken(
            token.UserId,
            newRefreshToken,
            DateTime.UtcNow.AddDays(7));
        
        token.Revoke(newRefreshTokenEntity.Id);

        // Get user
        var user = await _userRepository.GetByIdAsync(token.UserId, cancellationToken);
        if (user == null)
        {
            return Result.Failure<RefreshTokenResponseDto>("User not found.");
        }

        user.AddRefreshToken(newRefreshTokenEntity);
        await _refreshTokenRepository.AddAsync(newRefreshTokenEntity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Get user roles and permissions
        var roles = await GetUserRolesAsync(user, cancellationToken);
        var permissions = await GetUserPermissionsAsync(user, cancellationToken);

        // Generate new access token
        var claims = BuildClaims(user, roles, permissions);
        var accessToken = _tokenGenerator.GenerateAccessToken(claims);

        return Result.Success(new RefreshTokenResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = newRefreshToken,
            ExpiresIn = 900 // 15 minutes
        });
    }

    private async Task<List<string>> GetUserRolesAsync(User user, CancellationToken cancellationToken)
    {
        var roleIds = user.UserRoles.Select(ur => ur.RoleId).ToList();
        var roles = await _roleRepository.FindAsync(r => roleIds.Contains(r.Id), cancellationToken);
        return roles.Select(r => r.Name).ToList();
    }

    private async Task<List<string>> GetUserPermissionsAsync(User user, CancellationToken cancellationToken)
    {
        var roleIds = user.UserRoles.Select(ur => ur.RoleId).ToList();
        var roles = await _roleRepository.FindAsync(r => roleIds.Contains(r.Id), cancellationToken);
        
        var permissionIds = new List<Guid>();
        foreach (var role in roles)
        {
            permissionIds.AddRange(role.RolePermissions.Select(rp => rp.PermissionId));
        }
        
        var permissions = await _permissionRepository.FindAsync(
            p => permissionIds.Contains(p.Id),
            cancellationToken);
        
        return permissions.Select(p => p.Name).Distinct().ToList();
    }

    private List<Claim> BuildClaims(User user, List<string> roles, List<string> permissions)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Email, user.Email.Value)
        };

        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        foreach (var permission in permissions)
        {
            claims.Add(new Claim("permission", permission));
        }

        return claims;
    }
}

