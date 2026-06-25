using Harbr.Domain.Enums;
using MediatR;

namespace Harbr.Application.Users.Commands.UpdateUserRole;

public record UpdateUserRoleCommand(
    string TargetUserId,
    UserRole NewRole
) : IRequest<UpdateUserRoleResult>;

public record UpdateUserRoleResult(
    string UserId,
    string Email,
    UserRole Role
);