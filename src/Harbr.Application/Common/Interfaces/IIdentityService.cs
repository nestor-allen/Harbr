namespace Harbr.Application.Common.Interfaces;

public record CreateUserResult(bool Succeeded, IEnumerable<string> Errors);

public interface IIdentityService
{
    Task<CreateUserResult> CreateUserAsync(
        Guid tenantId,
        string email,
        string password);
}