using MediatR;
using SharedKernel.Common;

namespace Auth.Application.Queries.GetUserRoles;

public class GetUserRolesQuery : IRequest<Result<List<string>>>
{
    public Guid UserId { get; set; }
}


