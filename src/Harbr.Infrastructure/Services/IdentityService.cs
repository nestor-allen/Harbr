using Harbr.Application.Common.Interfaces;
using Harbr.Domain.Enums;
using Harbr.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;

namespace Harbr.Infrastructure.Services;

public class IdentityService : IIdentityService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly ITokenService _tokenService;

    public IdentityService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        ITokenService tokenService)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _tokenService = tokenService;
    }

    public async Task<CreateUserResult> CreateUserAsync(
        Guid tenantId,
        string email,
        string password)
    {
        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            TenantId = tenantId,
            Role = UserRole.Owner,
            FullName = email
        };

        var result = await _userManager.CreateAsync(user, password);

        return new CreateUserResult(
            result.Succeeded,
            result.Errors.Select(e => e.Description)
        );
    }

    public async Task<LoginUserResult> LoginAsync(string email, string password)
    {
        var user = await _userManager.FindByEmailAsync(email);

        if (user is null)
            return new LoginUserResult(false, null, null, null, Guid.Empty, "Invalid credentials");

        var result = await _signInManager.CheckPasswordSignInAsync(user, password, false);

        if (!result.Succeeded)
            return new LoginUserResult(false, null, null, null, Guid.Empty, "Invalid credentials");

        var token = _tokenService.GenerateToken(
            Guid.Parse(user.Id),
            user.TenantId,
            user.Email!,
            user.Role.ToString()
        );

        return new LoginUserResult(true, token, user.Email, user.Role.ToString(), user.TenantId, null);
    }
}