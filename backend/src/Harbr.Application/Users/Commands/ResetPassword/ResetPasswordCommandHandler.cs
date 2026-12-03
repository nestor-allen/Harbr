using Harbr.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Harbr.Application.Users.Commands.ResetPassword;

public class ResetPasswordCommandHandler : IRequestHandler<ResetPasswordCommand, ResetPasswordResult>
{
    private readonly IAppDbContext _db;
    private readonly IIdentityService _identityService;

    public ResetPasswordCommandHandler(IAppDbContext db, IIdentityService identityService)
    {
        _db = db;
        _identityService = identityService;
    }

    public async Task<ResetPasswordResult> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
    {
        if (request.NewPassword != request.ConfirmPassword)
            throw new InvalidOperationException("Passwords do not match");

        var resetToken = await _db.ResetPasswordTokens
            .FirstOrDefaultAsync(t => t.Token == request.Token, cancellationToken);

        if (resetToken is null)
            throw new InvalidOperationException("Invalid or expired token");

        if (resetToken.ExpiresAt < DateTime.UtcNow)
        {
            _db.ResetPasswordTokens.Remove(resetToken);
            await _db.SaveChangesAsync(cancellationToken);
            throw new InvalidOperationException("Invalid or expired token");
        }

        var result = await _identityService.ResetPasswordAsync(resetToken.Email, request.NewPassword);

        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join("; ", result.Errors));

        // Remove the token so it cannot be reused
        _db.ResetPasswordTokens.Remove(resetToken);
        await _db.SaveChangesAsync(cancellationToken);

        return new ResetPasswordResult("Password has been reset successfully.");
    }
}
