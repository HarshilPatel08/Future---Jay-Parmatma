using System.Security.Claims;
using Auth.Application.DTOs;
using Auth.Domain;
using Auth.Domain.Entities;
using Auth.Domain.Interfaces;
using MediatR;
using SharedKernel.Common;
using SharedKernel.Interfaces;
using Infrastructure.Security;

namespace Auth.Application.Commands.Login;

public class LoginCommandHandler : IRequestHandler<LoginCommand, Result<LoginResponseDto>>
{
    private readonly IRepository<User> _userRepository;
    private readonly IRepository<Role> _roleRepository;
    private readonly IRepository<Permission> _permissionRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenGenerator _tokenGenerator;
    private readonly IPermissionRegistry _permissionRegistry;
    private readonly IBruteForceProtectionService _bruteForceProtection;
    private readonly ISecurityAlertsService _securityAlerts;

    public LoginCommandHandler(
        IRepository<User> userRepository,
        IRepository<Role> roleRepository,
        IRepository<Permission> permissionRepository,
        IUnitOfWork unitOfWork,
        IPasswordHasher passwordHasher,
        ITokenGenerator tokenGenerator,
        IPermissionRegistry permissionRegistry,
        IBruteForceProtectionService bruteForceProtection,
        ISecurityAlertsService securityAlerts)
    {
        _userRepository = userRepository;
        _roleRepository = roleRepository;
        _permissionRepository = permissionRepository;
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
        _tokenGenerator = tokenGenerator;
        _permissionRegistry = permissionRegistry;
        _bruteForceProtection = bruteForceProtection;
        _securityAlerts = securityAlerts;
    }

    public async Task<Result<LoginResponseDto>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var identifier = request.Email.ToLowerInvariant();

        // Check if account is locked
        if (await _bruteForceProtection.IsAccountLockedAsync(identifier, cancellationToken))
        {
            await _securityAlerts.SendAlertAsync(
                "AccountLocked",
                $"Login attempt on locked account: {identifier}",
                new { Email = identifier },
                cancellationToken);
            
            return Result.Failure<LoginResponseDto>("Account is temporarily locked due to too many failed login attempts. Please try again later.");
        }

        // Find user by email
        var users = await _userRepository.FindAsync(
            u => u.Email.Value == identifier,
            cancellationToken);
        
        var user = users.FirstOrDefault();
        
        if (user == null || !_passwordHasher.VerifyPassword(request.Password, user.PasswordHash.Value))
        {
            // Record failed attempt
            await _bruteForceProtection.RecordFailedAttemptAsync(identifier, cancellationToken);
            
            var failedCount = await _bruteForceProtection.GetFailedAttemptCountAsync(identifier, cancellationToken);
            
            await _securityAlerts.SendAlertAsync(
                "FailedLogin",
                $"Failed login attempt for: {identifier}",
                new { Email = identifier, FailedAttempts = failedCount },
                cancellationToken);
            
            return Result.Failure<LoginResponseDto>("Invalid email or password.");
        }

        // Successful login - clear failed attempts
        await _bruteForceProtection.RecordSuccessfulAttemptAsync(identifier, cancellationToken);

        // Get user roles and permissions
        var roles = await GetUserRolesAsync(user, cancellationToken);
        var permissions = await GetUserPermissionsAsync(user, cancellationToken);

        // Generate tokens
        var claims = BuildClaims(user, roles, permissions);
        var accessToken = _tokenGenerator.GenerateAccessToken(claims);
        var refreshToken = _tokenGenerator.GenerateRefreshToken();

        // Create refresh token entity
        var refreshTokenEntity = new RefreshToken(
            user.Id,
            refreshToken,
            DateTime.UtcNow.AddDays(7));
        
        user.AddRefreshToken(refreshTokenEntity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(new LoginResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiresIn = 900, // 15 minutes
            User = new UserDto
            {
                Id = user.Id,
                Email = user.Email.Value,
                EmailVerified = user.EmailVerified,
                Roles = roles,
                Permissions = permissions
            }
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

