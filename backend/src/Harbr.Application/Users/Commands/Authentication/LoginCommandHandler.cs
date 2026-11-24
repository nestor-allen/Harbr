using Harbr.Application.Common.Interfaces;
using MediatR;

namespace Harbr.Application.Users.Commands.Authentication;

public class LoginCommandHandler : IRequestHandler<LoginCommand, LoginResult>
{
    private readonly IIdentityService _identityService;

    public LoginCommandHandler(IIdentityService identityService)
    {
        _identityService = identityService;
    }

    public async Task<LoginResult> Handle(
        LoginCommand request,
        CancellationToken cancellationToken)
    {
        var result = await _identityService.LoginAsync(
            request.Email,
            request.Password);

        if (!result.Succeeded)
            throw new UnauthorizedAccessException(result.Error ?? "Invalid credentials");

        return new LoginResult(
            result.UserId!,
            result.TenantId,
            result.Token!,
            result.Email!,
            result.Role!,
            result.FirstName!,
            result.LastName!,
            result.FullName!
        );
    }
}
