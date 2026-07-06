using Harbr.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Harbr.Application.Common.Interfaces;

public interface IAppDbContext
{
    DbSet<Tenant> Tenants { get; }
    DbSet<Project> Projects { get; }
    DbSet<ProjectTask> Tasks { get; }
    DbSet<InviteToken> InviteTokens { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}