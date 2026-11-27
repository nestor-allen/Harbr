using Harbr.Application.Common.Interfaces;
using MediatR;

namespace Harbr.Application.Users.Queries.GetUsers;

public class GetUsersQueryHandler
    : IRequestHandler<GetUsersQuery, IEnumerable<UserDto>>
{
    private readonly IIdentityService _identityService;
    private readonly ITenantService _tenantService;

    public GetUsersQueryHandler(
        IIdentityService identityService,
        ITenantService tenantService)
    {
        _identityService = identityService;
        _tenantService = tenantService;
    }

    public async Task<IEnumerable<UserDto>> Handle(
        GetUsersQuery request,
        CancellationToken cancellationToken)
    {
        var users = await _identityService
            .GetUsersByTenantAsync(_tenantService.GetCurrentTenantId());

        return users
            .OrderBy(u => u.LastName).ThenBy(u => u.FirstName)
            .Select(u => new UserDto(u.UserId, u.Email, u.Role.ToString(), u.FirstName, u.LastName));
    }
}