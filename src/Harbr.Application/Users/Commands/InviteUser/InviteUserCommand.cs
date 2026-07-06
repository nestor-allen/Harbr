using MediatR;

namespace Harbr.Application.Users.Commands.InviteUser;

public record InviteUserCommand(
    string Email,
    string Token
) : IRequest<InviteUserResult>;

public record InviteUserResult(
    string Email,
    string Message
);