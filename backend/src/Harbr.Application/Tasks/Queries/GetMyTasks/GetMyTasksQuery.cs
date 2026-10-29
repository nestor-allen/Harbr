using MediatR;

namespace Harbr.Application.Tasks.Queries.GetMyTasks;

public record GetMyTasksQuery(
    string UserId
) : IRequest<IEnumerable<MyTaskDto>>;