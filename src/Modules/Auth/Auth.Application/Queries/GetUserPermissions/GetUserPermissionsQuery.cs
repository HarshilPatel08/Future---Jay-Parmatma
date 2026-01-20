using MediatR;
using SharedKernel.Common;

namespace Auth.Application.Queries.GetUserPermissions;

public class GetUserPermissionsQuery : IRequest<Result<List<string>>>
{
    public Guid UserId { get; set; }
}


