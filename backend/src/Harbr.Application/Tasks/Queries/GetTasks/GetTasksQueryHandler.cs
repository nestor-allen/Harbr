using Harbr.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Harbr.Application.Tasks.Queries.GetTasks;

public class GetTasksQueryHandler
    : IRequestHandler<GetTasksQuery, GetTasksResult>
{
    private readonly IAppDbContext _db;

    public GetTasksQueryHandler(IAppDbContext db)
    {
        _db = db;
    }

    public async Task<GetTasksResult> Handle(
        GetTasksQuery request,
        CancellationToken cancellationToken)
    {
        var projectExists = await _db.Projects
            .AnyAsync(p => p.Id == request.ProjectId && p.DeletedAt == null,
                cancellationToken);

        if (!projectExists)
            throw new KeyNotFoundException("Project not found");

        var query = _db.Tasks
            .Where(t => t.ProjectId == request.ProjectId && t.DeletedAt == null);

        if (request.Status.HasValue)
            query = query.Where(t => t.Status == request.Status.Value);

        if (request.Priority.HasValue)
            query = query.Where(t => t.Priority == request.Priority.Value);

        if (!string.IsNullOrEmpty(request.AssignedTo))
            query = query.Where(t => t.AssignedTo == request.AssignedTo);

        var totalCount = await query.CountAsync(cancellationToken);

        var tasks = await query
            .OrderByDescending(t => t.CreatedAt)
            .ThenBy(t => t.Id)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(t => new TaskDto(
                t.Id,
                t.Title,
                t.Description,
                t.Status,
                t.Priority,
                t.AssignedTo,
                t.DueDate,
                t.IsCompleted,
                t.CreatedAt,
                t.UpdatedAt,
                t.ProjectId))
            .ToListAsync(cancellationToken);

        return new GetTasksResult(tasks, totalCount, request.Page, request.PageSize);
    }
}