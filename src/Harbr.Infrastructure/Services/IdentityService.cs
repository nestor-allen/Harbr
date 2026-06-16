using Harbr.Application.Common.Interfaces;
using Harbr.Domain.Enums;
using Harbr.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;

namespace Harbr.Infrastructure.Services;

public class IdentityService : IIdentityService
{
    private readonly UserManager<ApplicationUser> _userManager;

    public IdentityService(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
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
}