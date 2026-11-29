using Harbr.Application.Common.Interfaces;
using Harbr.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Harbr.Application.Projects.Queries.GetProjects;

public class GetProjectsQueryHandler
    : IRequestHandler<GetProjectsQuery, GetProjectsResult>
{
    private readonly IAppDbContext _db;

    public GetProjectsQueryHandler(IAppDbContext db)
    {
        _db = db;
    }

    public async Task<GetProjectsResult> Handle(
        GetProjectsQuery request,
        CancellationToken cancellationToken)
    {
        var query = _db.Projects.Where(p => p.DeletedAt == null);

        var totalCount = await query.CountAsync(cancellationToken);

        var projects = await query
            .OrderByDescending(p => p.CreatedAt)
            .ThenBy(p => p.Id)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(p => new ProjectDto(
                p.Id,
                p.Name,
                p.Description,
                p.CreatedAt,
                p.Tasks.Count(t => t.DeletedAt == null),
                p.Tasks.Count(t => t.DeletedAt == null && t.Status == StatusOnTask.ToDo),
                p.Tasks.Count(t => t.DeletedAt == null && t.Status == StatusOnTask.InProgress),
                p.Tasks.Count(t => t.DeletedAt == null && t.Status == StatusOnTask.Done)
            ))
            .ToListAsync(cancellationToken);

        return new GetProjectsResult(projects, totalCount, request.Page, request.PageSize);
    }
}