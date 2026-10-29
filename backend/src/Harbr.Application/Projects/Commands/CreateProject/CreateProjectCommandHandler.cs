using Harbr.Application.Common.Interfaces;
using Harbr.Domain.Entities;
using MediatR;

namespace Harbr.Application.Projects.Commands.CreateProject;

public class CreateProjectCommandHandler
    : IRequestHandler<CreateProjectCommand, CreateProjectResult>
{
    private readonly IAppDbContext _db;
    private readonly ITenantService _tenantService;

    public CreateProjectCommandHandler(
        IAppDbContext db,
        ITenantService tenantService)
    {
        _db = db;
        _tenantService = tenantService;
    }

    public async Task<CreateProjectResult> Handle(
        CreateProjectCommand request,
        CancellationToken cancellationToken)
    {
        var project = new Project
        {
            Id = Guid.NewGuid(),
            TenantId = _tenantService.GetCurrentTenantId(),
            Name = request.Name,
            Description = request.Description
        };

        _db.Projects.Add(project);
        await _db.SaveChangesAsync(cancellationToken);

        return new CreateProjectResult(
            project.Id,
            project.Name,
            project.Description,
            project.CreatedAt);
    }
}