namespace Harbr.Application.Common.Interfaces;

public record CreateUserResult(bool Succeeded, IEnumerable<string> Errors);
public record LoginUserResult(
    bool Succeeded,
    string? Token,
    string? Email,
    string? Role,
    Guid TenantId,
    string? Error);

public interface IIdentityService
{
    Task<CreateUserResult> CreateUserAsync(
        Guid tenantId,
        string email,
        string password);

    Task<LoginUserResult> LoginAsync(
        string email,
        string password);
}