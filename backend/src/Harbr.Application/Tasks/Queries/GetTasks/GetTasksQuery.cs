using Harbr.Domain.Enums;
using MediatR;

namespace Harbr.Application.Tasks.Queries.GetTasks;

public record GetTasksQuery(
    Guid ProjectId,
    StatusOnTask? Status = null,
    TaskPriority? Priority = null,
    string? AssignedTo = null,
    int Page = 1,
    int PageSize = 20
) : IRequest<GetTasksResult>;

public record GetTasksResult(
    IEnumerable<TaskDto> Tasks,
    int TotalCount,
    int Page,
    int PageSize
);