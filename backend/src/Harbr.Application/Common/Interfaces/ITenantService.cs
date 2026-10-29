namespace Harbr.Application.Common.Interfaces;

public interface ITenantService
{
    Guid GetCurrentTenantId();
    void SetTenant(Guid tenantId);
}