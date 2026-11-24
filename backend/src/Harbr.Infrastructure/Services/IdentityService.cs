using Harbr.Application.Common.Interfaces;
using Harbr.Domain.Enums;
using Harbr.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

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
        string password,
        UserRole role,
        string firstName,
        string lastName)
    {
        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            TenantId = tenantId,
            Role = role,
            FirstName = firstName,
            LastName = lastName,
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
            return new LoginUserResult(false, null, null, null, null, Guid.Empty, null, null, null, "Invalid credentials");

        var result = await _signInManager.CheckPasswordSignInAsync(user, password, false);

        if (!result.Succeeded)
            return new LoginUserResult(false, null, null, null, null, Guid.Empty, null, null, null, "Invalid credentials");

        var token = _tokenService.GenerateToken(
            Guid.Parse(user.Id),
            user.TenantId,
            user.Email!,
            user.Role.ToString()
        );

        return new LoginUserResult(
            true,
            token,
            user.Email,
            user.Role.ToString(),
            user.Id,
            user.TenantId,
            user.FirstName,
            user.LastName,
            user.FullName,
            null);
    }

    public async Task<UserResult?> GetUserByIdAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);

        if (user is null)
            return null;

        return new UserResult(
            user.Id,
            user.Email!,
            user.Role,
            user.TenantId,
            user.FirstName,
            user.LastName
            );
    }

    public async Task<IEnumerable<UserResult>> GetUsersByTenantAsync(Guid tenantId)
    {
        var users = await _userManager.Users
        .Where(u => u.TenantId == tenantId)
        .ToListAsync();

        return users.Select(u => new UserResult(
            u.Id,
            u.Email!,
            u.Role,
            u.TenantId,
            u.FirstName,
            u.LastName
        ));
    }

    public async Task<CreateUserResult> UpdateUserRoleAsync(string userId, UserRole newRole)
    {
        var user = await _userManager.FindByIdAsync(userId);

        if (user is null)
            return new CreateUserResult(false, ["User not found"]);

        user.Role = newRole;

        var result = await _userManager.UpdateAsync(user);

        return new CreateUserResult(
            result.Succeeded,
            result.Errors.Select(e => e.Description));
    }

    public async Task<CreateUserResult> ResetPasswordAsync(string email, string newPassword)
    {
        var user = await _userManager.FindByEmailAsync(email);

        if (user is null)
            return new CreateUserResult(false, ["User not found"]);

        var identityToken = await _userManager.GeneratePasswordResetTokenAsync(user);
        var result = await _userManager.ResetPasswordAsync(user, identityToken, newPassword);

        return new CreateUserResult(
            result.Succeeded,
            result.Errors.Select(e => e.Description));
    }
    public async Task<bool> EmailExistsAsync(string email)
        => await _userManager.FindByEmailAsync(email) is not null;
}
