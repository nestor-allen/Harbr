using System.Security.Cryptography;
using Harbr.Application.Common.Interfaces;
using Harbr.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Harbr.Application.Users.Commands.RequestPasswordReset;

public class RequestPasswordResetCommandHandler
    : IRequestHandler<RequestPasswordResetCommand, RequestPasswordResetResult>
{
    private const string GenericMessage =
        "If that email is registered, a reset link has been sent.";

    private readonly IEmailService _emailService;
    private readonly IAppDbContext _db;
    private readonly IIdentityService _identityService;

    public RequestPasswordResetCommandHandler(
        IEmailService emailService,
        IAppDbContext db,
        IIdentityService identityService)
    {
        _emailService = emailService;
        _db = db;
        _identityService = identityService;
    }

    public async Task<RequestPasswordResetResult> Handle(
        RequestPasswordResetCommand request,
        CancellationToken cancellationToken)
    {
        if (!await _identityService.EmailExistsAsync(request.Email))
            return new RequestPasswordResetResult(GenericMessage);
            
        var previous = await _db.ResetPasswordTokens
            .Where(t => t.Email == request.Email)
            .ToListAsync(cancellationToken);
        _db.ResetPasswordTokens.RemoveRange(previous);

        var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))
            .Replace("/", "_")
            .Replace("+", "-")
            .TrimEnd('=');

        _db.ResetPasswordTokens.Add(new ResetPasswordToken
        {
            Id = Guid.NewGuid(),
            Email = request.Email,
            Token = token,
            ExpiresAt = DateTime.UtcNow.AddHours(1)
        });

        await _db.SaveChangesAsync(cancellationToken);
        await _emailService.SendResetPassword(request.Email, token);

        return new RequestPasswordResetResult(GenericMessage);
    }
}