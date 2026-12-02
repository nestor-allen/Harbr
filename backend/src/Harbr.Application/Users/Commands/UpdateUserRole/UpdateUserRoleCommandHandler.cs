using Harbr.Application.Common.Interfaces;
using Harbr.Domain.Enums;
using MediatR;

namespace Harbr.Application.Users.Commands.UpdateUserRole;

public class UpdateUserRoleCommandHandler : IRequestHandler<UpdateUserRoleCommand, UpdateUserRoleResult>
{
    private readonly IIdentityService _identityService;
    private readonly ITenantService _tenantService;

    public UpdateUserRoleCommandHandler(
        IIdentityService identityService,
        ITenantService tenantService)
    {
        _identityService = identityService;
        _tenantService = tenantService;
    }

    public async Task<UpdateUserRoleResult> Handle(UpdateUserRoleCommand request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantService.GetCurrentTenantId();
        var user = await _identityService.GetUserByIdAsync(request.TargetUserId);

        if (user is null || user.TenantId != tenantId)
            throw new KeyNotFoundException("User not found");

        if (user.Role == UserRole.Owner && request.NewRole != UserRole.Owner)
        {
            var owners = (await _identityService.GetUsersByTenantAsync(tenantId))
                .Count(u => u.Role == UserRole.Owner);

            if (owners <= 1)
                throw new InvalidOperationException("A workspace needs at least one owner");
        }

        var result = await _identityService.UpdateUserRoleAsync(request.TargetUserId, request.NewRole);

        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join(", ", result.Errors));

        return new UpdateUserRoleResult(
            user.UserId,
            user.Email,
            request.NewRole.ToString());
    }
}