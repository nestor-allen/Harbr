using Harbr.Infrastructure.MultiTenancy;
using Harbr.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace Harbr.API.Middleware;

public class TenantResolutionMiddleware
{
    private readonly RequestDelegate _next;

    public TenantResolutionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(
        HttpContext context,
        TenantService tenantService,
        IDistributedCache cache,
        AppDbContext db)
    {
        // First try to resolve from JWT claim
        var tenantClaim = context.User.FindFirst("tenant_id")?.Value;

        if (!string.IsNullOrEmpty(tenantClaim) &&
            Guid.TryParse(tenantClaim, out var tenantId))
        {
            tenantService.SetTenant(tenantId);
            await _next(context);
            return;
        }

        // Fall back to header-based resolution with Redis cache
        var subdomain = context.Request.Headers["X-Tenant-ID"].FirstOrDefault();

        if (!string.IsNullOrEmpty(subdomain))
        {
            var cacheKey = $"tenant:{subdomain}";
            var cached = await cache.GetStringAsync(cacheKey);

            if (cached is not null)
            {
                var cachedTenantId = Guid.Parse(cached);
                tenantService.SetTenant(cachedTenantId);
            }
            else
            {
                var tenant = await db.Tenants
                    .FirstOrDefaultAsync(t => t.Subdomain == subdomain);

                if (tenant is not null)
                {
                    await cache.SetStringAsync(
                        cacheKey,
                        tenant.Id.ToString(),
                        new DistributedCacheEntryOptions
                        {
                            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10)
                        });

                    tenantService.SetTenant(tenant.Id);
                }
            }
        }

        await _next(context);
    }
}