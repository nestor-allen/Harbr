using Harbr.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Harbr.Infrastructure.Persistence;

public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        optionsBuilder.UseNpgsql(
            "Host=localhost;Database=harbrdb;Username=postgres;Password=postgres");

        return new AppDbContext(optionsBuilder.Options, new NullTenantService());
    }
}

public class NullTenantService : ITenantService
{
    public Guid GetCurrentTenantId() => Guid.Empty;
    public void SetTenant(Guid tenantId) { }
}