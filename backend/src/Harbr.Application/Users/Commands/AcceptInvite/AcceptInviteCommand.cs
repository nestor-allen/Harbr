using MediatR;

namespace Harbr.Application.Users.Commands.AcceptInvite;

public record AcceptInviteCommand(
    string Token,
    string FirstName,
    string LastName,
    string Password
) : IRequest<AcceptInviteResult>;

public record AcceptInviteResult(
    string Email,
    Guid TenantId,
    string Message
);