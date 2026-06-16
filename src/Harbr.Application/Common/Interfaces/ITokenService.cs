namespace Harbr.Application.Common.Interfaces;

public interface ITokenService
{
    string GenerateToken(Guid userId, Guid tenantId, string email, string role);
}