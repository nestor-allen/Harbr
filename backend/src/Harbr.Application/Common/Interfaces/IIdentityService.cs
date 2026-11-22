using Harbr.Domain.Enums;

namespace Harbr.Application.Common.Interfaces;

public record CreateUserResult(bool Succeeded, IEnumerable<string> Errors);

public record LoginUserResult(
    bool Succeeded,
    string? Token,
    string? Email,
    string? Role,
    string? UserId,
    Guid TenantId,
    string? Error);
public record UserResult(
    string UserId,
    string Email,
    UserRole Role,
    Guid TenantId
    );

public interface IIdentityService
{
    Task<CreateUserResult> CreateUserAsync(
        Guid tenantId,
        string email,
        string password);

    Task<LoginUserResult> LoginAsync(
        string email,
        string password);

    Task<UserResult?> GetUserByIdAsync(
        string userId
        );

    Task<IEnumerable<UserResult>> GetUsersByTenantAsync(
        Guid tenantId
        );

    Task<CreateUserResult> UpdateUserRoleAsync(
        string userId,
        UserRole newRole
        );

    Task<CreateUserResult> ResetPasswordAsync(
    string email,
    string newPassword
    );
}
