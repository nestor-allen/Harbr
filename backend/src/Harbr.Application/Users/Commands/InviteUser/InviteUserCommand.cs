using MediatR;

namespace Harbr.Application.Users.Commands.InviteUser;

public record InviteUserCommand(
    string Email
) : IRequest<InviteUserResult>;

public record InviteUserResult(
    string Email,
    string Message
);
