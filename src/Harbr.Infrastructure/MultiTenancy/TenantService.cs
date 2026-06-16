using Harbr.Application.Common.Interfaces;

namespace Harbr.Infrastructure.MultiTenancy;

public class TenantService : ITenantService
{
  public Guid _tenantId = Guid.Empty;
  public Guid GetCurrentTenantId() => _tenantId;
  
  public void SetTenant(Guid tenantId)
  {
    _tenantId = tenantId;
  }
}