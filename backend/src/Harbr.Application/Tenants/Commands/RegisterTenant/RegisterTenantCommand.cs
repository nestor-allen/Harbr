using MediatR;

namespace Harbr.Application.Tenants.Commands.RegisterTenant;

public record RegisterTenantCommand(
    string CompanyName,
    string Subdomain,
    string AdminEmail,
    string AdminPassword,
    string FirstName,
    string LastName) : IRequest<RegisterTenantResult>;

public record RegisterTenantResult(
    Guid TenantId,
    string Subdomain
);