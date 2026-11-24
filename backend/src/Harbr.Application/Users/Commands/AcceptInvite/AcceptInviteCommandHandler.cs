using Harbr.Application.Common.Interfaces;
using Harbr.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Harbr.Application.Users.Commands.AcceptInvite;

public class AcceptInviteCommandHandler
    : IRequestHandler<AcceptInviteCommand, AcceptInviteResult>
{
    private readonly IAppDbContext _db;
    private readonly IIdentityService _identityService;

    public AcceptInviteCommandHandler(
        IAppDbContext db,
        IIdentityService identityService)
    {
        _db = db;
        _identityService = identityService;
    }

    public async Task<AcceptInviteResult> Handle(
        AcceptInviteCommand request,
        CancellationToken cancellationToken)
    {
        // Find the invite token
        var invite = await _db.InviteTokens
            .FirstOrDefaultAsync(t => t.Token == request.Token, cancellationToken);

        if (invite is null)
            throw new KeyNotFoundException("Invalid invite token");

        if (invite.IsUsed)
            throw new InvalidOperationException("Invite token has already been used");

        if (invite.ExpiresAt < DateTime.UtcNow)
            throw new InvalidOperationException("Invite token has expired");

        // Create the user
        var result = await _identityService.CreateUserAsync(
            invite.TenantId,
            invite.Email,
            request.Password,
            UserRole.Member,
            request.FirstName,
            request.LastName
            );

        if (!result.Succeeded)
            throw new InvalidOperationException(
                string.Join(", ", result.Errors));

        // Mark token as used
        invite.IsUsed = true;
        await _db.SaveChangesAsync(cancellationToken);

        return new AcceptInviteResult(
            invite.Email,
            invite.TenantId,
            "Account created successfully");
    }
}
