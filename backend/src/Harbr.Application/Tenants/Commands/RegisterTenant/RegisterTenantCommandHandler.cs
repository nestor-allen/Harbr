using MediatR;
using Harbr.Domain.Entities;
using Harbr.Domain.Enums;
using Harbr.Application.Common.Interfaces;

namespace Harbr.Application.Tenants.Commands.RegisterTenant;

public class RegisterTenantCommandHandler
    : IRequestHandler<RegisterTenantCommand, RegisterTenantResult>
{
    private readonly IAppDbContext _db;
    private readonly IIdentityService _identityService;

    public RegisterTenantCommandHandler(
        IAppDbContext db,
        IIdentityService identityService)
    {
        _db = db;
        _identityService = identityService;
    }

    public async Task<RegisterTenantResult> Handle(
        RegisterTenantCommand request,
        CancellationToken cancellationToken)
    {
        // Check subdomain is available
        var subdomainTaken = _db.Tenants
            .Any(t => t.Subdomain == request.Subdomain);

        if (subdomainTaken)
            throw new InvalidOperationException("Subdomain is already taken");

        // Create tenant
        var tenant = new Tenant
        {
            Id = Guid.NewGuid(),
            Name = request.CompanyName,
            Subdomain = request.Subdomain
        };

        _db.Tenants.Add(tenant);

        // Create owner/admin user
        var result = await _identityService.CreateUserAsync(
            tenant.Id,
            request.AdminEmail,
            request.AdminPassword,
            UserRole.Owner,
            request.FirstName,
            request.LastName
        );

        if (!result.Succeeded)
            throw new InvalidOperationException(
                string.Join(", ", result.Errors));

        await _db.SaveChangesAsync(cancellationToken);

        return new RegisterTenantResult(tenant.Id, tenant.Subdomain);
    }
}