using Harbr.Application.Common.Interfaces;
using Harbr.Domain.Entities;
using MediatR;

namespace Harbr.Application.Users.Commands.RequestPasswordReset;

public class RequestPasswordResetCommandHandler : IRequestHandler<RequestPasswordResetCommand, RequestPasswordResetResult>
{
    private readonly IEmailService _emailService;
    private readonly IAppDbContext _db;

    public RequestPasswordResetCommandHandler(IEmailService emailService, IAppDbContext db)
    {
        _emailService = emailService;
        _db = db;
    }

    public async Task<RequestPasswordResetResult> Handle(RequestPasswordResetCommand request, CancellationToken cancellationToken)
    {
        var token = Convert.ToBase64String(Guid.NewGuid().ToByteArray())
            .Replace("/", "_")
            .Replace("+", "-")
            .TrimEnd('=');

        var resetPasswordToken = new ResetPasswordToken
        {
            Id = Guid.NewGuid(),
            Email = request.Email,
            Token = token,
            ExpiresAt = DateTime.UtcNow.AddHours(48)
        };

        _db.ResetPasswordTokens.Add(resetPasswordToken);
        await _db.SaveChangesAsync(cancellationToken);
        await _emailService.SendResetPassword(request.Email, token);

        return new RequestPasswordResetResult("If that email is registered, a reset link has been sent.");
    }
}