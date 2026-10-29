using MediatR;

namespace Harbr.Application.Tasks.Commands.AssignTask;

public record AssignTaskCommand(
    Guid TaskId,
    string? AssignedTo
) : IRequest<AssignTaskResult>;

public record AssignTaskResult(
    Guid Id,
    string Title,
    string? AssignedTo
);