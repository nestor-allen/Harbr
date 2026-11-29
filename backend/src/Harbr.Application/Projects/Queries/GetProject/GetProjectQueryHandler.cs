using Harbr.Application.Common.Interfaces;
using Harbr.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Harbr.Application.Projects.Queries.GetProject;

public class GetProjectQueryHandler : IRequestHandler<GetProjectQuery, ProjectDto>
{
    private readonly IAppDbContext _db;

    public GetProjectQueryHandler(IAppDbContext db)
    {
        _db = db;
    }

    public async Task<ProjectDto> Handle(
        GetProjectQuery request,
        CancellationToken cancellationToken)
    {
        var project = await _db.Projects
            .Where(p => p.Id == request.ProjectId && p.DeletedAt == null)
            .Select(p => new ProjectDto(
                p.Id,
                p.Name,
                p.Description,
                p.CreatedAt,
                p.Tasks.Count(t => t.DeletedAt == null),
                p.Tasks.Count(t => t.DeletedAt == null && t.Status == StatusOnTask.ToDo),
                p.Tasks.Count(t => t.DeletedAt == null && t.Status == StatusOnTask.InProgress),
                p.Tasks.Count(t => t.DeletedAt == null && t.Status == StatusOnTask.Done)))
            .FirstOrDefaultAsync(cancellationToken);

        return project ?? throw new KeyNotFoundException("Project not found");
    }
}