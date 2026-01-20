using Auth.Domain.Entities;
using MediatR;
using SharedKernel.Common;
using SharedKernel.Interfaces;

namespace Auth.Application.Queries.GetUserPermissions;

public class GetUserPermissionsQueryHandler : IRequestHandler<GetUserPermissionsQuery, Result<List<string>>>
{
    private readonly IRepository<User> _userRepository;
    private readonly IRepository<Role> _roleRepository;
    private readonly IRepository<Permission> _permissionRepository;

    public GetUserPermissionsQueryHandler(
        IRepository<User> userRepository,
        IRepository<Role> roleRepository,
        IRepository<Permission> permissionRepository)
    {
        _userRepository = userRepository;
        _roleRepository = roleRepository;
        _permissionRepository = permissionRepository;
    }

    public async Task<Result<List<string>>> Handle(GetUserPermissionsQuery request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);
        if (user == null)
        {
            return Result.Failure<List<string>>("User not found.");
        }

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
        
        return Result.Success(permissions.Select(p => p.Name).Distinct().ToList());
    }
}


