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
    string? FirstName,
    string? LastName,
    string? FullName,
    string? Error);
public record UserResult(
    string UserId,
    string Email,
    UserRole Role,
    Guid TenantId,
    string FirstName,
    string LastName
    )
{
    public string FullName =>
    string.IsNullOrWhiteSpace($"{FirstName}{LastName}")
        ? Email
        : $"{FirstName} {LastName}".Trim();
}

public interface IIdentityService
{
    Task<CreateUserResult> CreateUserAsync(
    Guid tenantId,
    string email,
    string password,
    UserRole role,
    string FirstName,
    string LastName);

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

    Task<bool> EmailExistsAsync(string email);
}
