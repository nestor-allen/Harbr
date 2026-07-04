using Harbr.Application.Common.Interfaces;
using Harbr.Domain.Entities;
using MediatR;

namespace Harbr.Application.Users.Commands.InviteUser;

public class InviteUserCommandHandler
    : IRequestHandler<InviteUserCommand, InviteUserResult>
{
    private readonly IEmailInviteService _emailInviteService;
    private readonly IAppDbContext _db;
    private readonly ITenantService _tenantService;

    public InviteUserCommandHandler(IEmailInviteService emailInviteService, IAppDbContext db, ITenantService tenantService)
    {
        _emailInviteService = emailInviteService;
        _db = db;
        _tenantService = tenantService;
    }

    public async Task<InviteUserResult> Handle(
        InviteUserCommand request,
        CancellationToken cancellationToken)
    {
        // get tenant id
        var tenantId = _tenantService.GetCurrentTenantId();
        // create invite token and store it
        var token = Convert.ToBase64String(Guid.NewGuid().ToByteArray())
            .Replace("/", "_")
            .Replace("+", "-")
            .TrimEnd('=');

        var inviteToken = new InviteToken
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Email = request.Email,
            Token = token,
            ExpiresAt = DateTime.UtcNow.AddHours(48),
        };

        _db.InviteTokens.Add(inviteToken);
        await _db.SaveChangesAsync(cancellationToken);

        await _emailInviteService.SendInvite(request.Email, request.Token);

        return new InviteUserResult(
            request.Email,
            "Invitation sent successfully");
    }
}