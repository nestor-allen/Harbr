using Harbr.Application.Common.Interfaces;
using MediatR;

namespace Harbr.Application.Users.Commands.UpdateUserRole;

public class UpdateUserRoleCommandHandler : IRequestHandler<UpdateUserRoleCommand, UpdateUserRoleResult>
{
    private readonly IIdentityService _identityService;

    public UpdateUserRoleCommandHandler(IIdentityService identityService)
    {
        _identityService = identityService;
    }

    public async Task<UpdateUserRoleResult> Handle(UpdateUserRoleCommand request, CancellationToken cancellationToken)
    {
        var user = await _identityService.GetUserByIdAsync(request.TargetUserId);

        if (user is null)
            throw new KeyNotFoundException("User not found");
        
        var result = await _identityService.UpdateUserRoleAsync(request.TargetUserId, request.NewRole);

        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join(", ", result.Errors));

        return new UpdateUserRoleResult(
            user.UserId,
            user.Email,
            request.NewRole.ToString());
    }
}
