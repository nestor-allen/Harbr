using MediatR;

namespace Harbr.Application.Users.Commands.Authentication;

public record LoginCommand(
    string Email,
    string Password
) : IRequest<LoginResult>;

public record LoginResult(
    string UserId,
    Guid TenantId,
    string Token,
    string Email,
    string Role,
    string FirstName,
    string LastName,
    string FullName
);
