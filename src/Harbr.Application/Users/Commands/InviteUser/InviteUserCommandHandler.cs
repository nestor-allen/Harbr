using Harbr.Application.Common.Interfaces;
using MediatR;

namespace Harbr.Application.Users.Commands.InviteUser;

public class InviteUserCommandHandler
    : IRequestHandler<InviteUserCommand, InviteUserResult>
{
    private readonly IEmailInviteService _emailInviteService;

    public InviteUserCommandHandler(IEmailInviteService emailInviteService)
    {
        _emailInviteService = emailInviteService;
    }

    public async Task<InviteUserResult> Handle(
        InviteUserCommand request,
        CancellationToken cancellationToken)
    {
        await _emailInviteService.SendInvite(request.Email);

        return new InviteUserResult(
            request.Email,
            "Invitation sent successfully");
    }
}