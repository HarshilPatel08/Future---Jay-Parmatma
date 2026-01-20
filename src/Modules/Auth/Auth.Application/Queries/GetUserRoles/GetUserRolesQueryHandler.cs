using Auth.Domain.Entities;
using MediatR;
using SharedKernel.Common;
using SharedKernel.Interfaces;

namespace Auth.Application.Queries.GetUserRoles;

public class GetUserRolesQueryHandler : IRequestHandler<GetUserRolesQuery, Result<List<string>>>
{
    private readonly IRepository<User> _userRepository;
    private readonly IRepository<Role> _roleRepository;

    public GetUserRolesQueryHandler(
        IRepository<User> userRepository,
        IRepository<Role> roleRepository)
    {
        _userRepository = userRepository;
        _roleRepository = roleRepository;
    }

    public async Task<Result<List<string>>> Handle(GetUserRolesQuery request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);
        if (user == null)
        {
            return Result.Failure<List<string>>("User not found.");
        }

        var roleIds = user.UserRoles.Select(ur => ur.RoleId).ToList();
        var roles = await _roleRepository.FindAsync(r => roleIds.Contains(r.Id), cancellationToken);
        
        return Result.Success(roles.Select(r => r.Name).ToList());
    }
}


