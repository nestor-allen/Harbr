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
    public DbSet<InviteToken> InviteTokens => Set<InviteToken>();
    public DbSet<ResetPasswordToken> ResetPasswordTokens => Set<ResetPasswordToken>();
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Project>()
            .HasQueryFilter(p => p.TenantId == _tenantService.GetCurrentTenantId());

        builder.Entity<ProjectTask>()
            .HasQueryFilter(t => t.TenantId == _tenantService.GetCurrentTenantId());
    }
}
