using Harbr.Infrastructure.MultiTenancy;

namespace Harbr.API.Middleware;

public class TenantResolutionMiddleware
{
    private readonly RequestDelegate _next;

    public TenantResolutionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, TenantService tenantService)
    {
        var tenantClaim = context.User.FindFirst("tenant_id")?.Value;

        if (!string.IsNullOrEmpty(tenantClaim) && Guid.TryParse(tenantClaim, out var tenantId))
        {
            tenantService.SetTenant(tenantId);
        }

        await _next(context);
    }
}
