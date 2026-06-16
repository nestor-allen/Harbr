using Microsoft.EntityFrameworkCore;
using Harbr.Domain.Entities;
using Harbr.Infrastructure.Identity;
using Harbr.Application.Common.Interfaces;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
namespace Harbr.Infrastructure.Persistence;

public class AppDbContext : IdentityDbContext<ApplicationUser>, IAppDbContext
{
    private readonly ITenantService _tenantService;

    public AppDbContext(DbContextOptions<AppDbContext> options, ITenantService tenantService)
        : base(options)
    {
        _tenantService = tenantService;
    }

    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<ProjectTask> Tasks => Set<ProjectTask>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        var tenantId = _tenantService.GetCurrentTenantId();

        builder.Entity<Project>()
            .HasQueryFilter(p => p.TenantId == tenantId);

        builder.Entity<ProjectTask>()
            .HasQueryFilter(t => t.TenantId == tenantId);
    }
}