using Harbr.Application.Common.Interfaces;
using Harbr.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Harbr.Application.Tasks.Queries.GetMyTasks;

public class GetMyTasksQueryHandler
    : IRequestHandler<GetMyTasksQuery, IEnumerable<MyTaskDto>>
{
    private readonly IAppDbContext _db;

    public GetMyTasksQueryHandler(IAppDbContext db)
    {
        _db = db;
    }

    public async Task<IEnumerable<MyTaskDto>> Handle(
        GetMyTasksQuery request,
        CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;

        var tasks = await _db.Tasks
            .Where(t => t.AssignedTo == request.UserId && t.DeletedAt == null)
            .OrderBy(t => t.DueDate)
            .Select(t => new MyTaskDto(
                t.Id,
                t.Title,
                t.Description,
                t.Status,
                t.Priority,
                t.DueDate,
                t.ProjectId,
                t.DueDate != null &&
                t.DueDate < now &&
                t.Status != StatusOnTask.Done))
            .ToListAsync(cancellationToken);

        return tasks;
    }
}