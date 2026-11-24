using System.Security.Cryptography;
using Harbr.Application.Common.Interfaces;
using Harbr.Domain.Entities;
using MediatR;

namespace Harbr.Application.Users.Commands.InviteUser;

public class InviteUserCommandHandler
    : IRequestHandler<InviteUserCommand, InviteUserResult>
{
    private readonly IEmailService _emailService;
    private readonly IAppDbContext _db;
    private readonly ITenantService _tenantService;
    private readonly IIdentityService _identityService;

    public InviteUserCommandHandler(
        IEmailService emailService, 
        IAppDbContext db, 
        ITenantService tenantService, 
        IIdentityService identityService)
    {
        _emailService = emailService;
        _db = db;
        _tenantService = tenantService;
        _identityService = identityService;
    }

    public async Task<InviteUserResult> Handle(
        InviteUserCommand request,
        CancellationToken cancellationToken)
    {
        if (await _identityService.EmailExistsAsync(request.Email))
            throw new InvalidOperationException("A user with this email already exists.");
            
        // get tenant id
        var tenantId = _tenantService.GetCurrentTenantId();
        // create invite token and store it
        var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))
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

        await _emailService.SendInvite(request.Email, token);

        return new InviteUserResult(
            request.Email,
            "Invitation sent successfully");
    }
}