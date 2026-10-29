using Harbr.Application.Common.Interfaces;
using Harbr.Domain.Entities;
using Harbr.Infrastructure.MultiTenancy;
using Harbr.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Shouldly;
using Testcontainers.PostgreSql;

namespace Harbr.IntegrationTests.Tenants;

public class TenantIsolationTests : IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:16")
    .Build();

    private AppDbContext _dbContext = null!;
    private TenantService _tenantService = null!;

    public async Task InitializeAsync()
    {
        await _postgres.StartAsync();

        _tenantService = new TenantService();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(_postgres.GetConnectionString())
            .Options;

        _dbContext = new AppDbContext(options, _tenantService);
        await _dbContext.Database.MigrateAsync();
    }

    public async Task DisposeAsync()
    {
        await _dbContext.DisposeAsync();
        await _postgres.DisposeAsync();
    }

    [Fact]
    public async Task GetProjects_ShouldOnlyReturnCurrentTenantProjects()
    {
        // create two tenants
        var tenantA = new Tenant { Id = Guid.NewGuid(), Name = "Acme Corp", Subdomain = "acme" };
        var tenantB = new Tenant { Id = Guid.NewGuid(), Name = "Wayne Enterprises", Subdomain = "wayne" };

        _dbContext.Tenants.Add(tenantA);
        _dbContext.Tenants.Add(tenantB);
        await _dbContext.SaveChangesAsync();

        // Insert project for Tenant A: bypass filter with raw SQL
        await _dbContext.Database.ExecuteSqlRawAsync(
            "INSERT INTO \"Projects\" (\"Id\", \"TenantId\", \"Name\", \"Description\", \"CreatedAt\", \"UpdatedAt\") VALUES ({0}, {1}, {2}, {3}, {4}, {5})",
            Guid.NewGuid(), tenantA.Id, "Acme Project", "", DateTime.UtcNow, DateTime.UtcNow);

        // Insert project for Tenant B: bypass filter with raw SQL
        await _dbContext.Database.ExecuteSqlRawAsync(
            "INSERT INTO \"Projects\" (\"Id\", \"TenantId\", \"Name\", \"Description\", \"CreatedAt\", \"UpdatedAt\") VALUES ({0}, {1}, {2}, {3}, {4}, {5})",
            Guid.NewGuid(), tenantB.Id, "Wayne Project", "", DateTime.UtcNow, DateTime.UtcNow);

        // query as Tenant A
        _tenantService.SetTenant(tenantA.Id);
        var projects = await _dbContext.Projects.ToListAsync();

        // only see Tenant A's project
        projects.Count.ShouldBe(1);
        projects[0].Name.ShouldBe("Acme Project");
    }

    [Fact]
    public async Task GetProjects_AsWrongTenant_ShouldReturnZeroRows()
    {
        // create a tenant and a project
        var tenantA = new Tenant { Id = Guid.NewGuid(), Name = "Acme Corp", Subdomain = "acme2" };
        var tenantB = new Tenant { Id = Guid.NewGuid(), Name = "Wayne Enterprises", Subdomain = "wayne2" };

        _dbContext.Tenants.Add(tenantA);
        _dbContext.Tenants.Add(tenantB);
        await _dbContext.SaveChangesAsync();

        // Insert project for Tenant A directly
        await _dbContext.Database.ExecuteSqlRawAsync(
            "INSERT INTO \"Projects\" (\"Id\", \"TenantId\", \"Name\", \"Description\", \"CreatedAt\", \"UpdatedAt\") VALUES ({0}, {1}, {2}, {3}, {4}, {5})",
            Guid.NewGuid(), tenantA.Id, "Acme Project", "", DateTime.UtcNow, DateTime.UtcNow);

        // query as Tenant B
        _tenantService.SetTenant(tenantB.Id);
        var projects = await _dbContext.Projects.ToListAsync();

        // Tenant B sees zero rows
        projects.Count.ShouldBe(0);
    }
}