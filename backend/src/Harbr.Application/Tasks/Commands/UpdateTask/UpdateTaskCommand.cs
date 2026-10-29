using Harbr.Domain.Enums;
using MediatR;

namespace Harbr.Application.Tasks.Commands.UpdateTask;

public record UpdateTaskCommand(
    Guid TaskId,
    string Title,
    string Description,
    TaskPriority Priority,
    DateTime? DueDate,
    string? AssignedTo
) : IRequest<UpdateTaskResult>;

public record UpdateTaskResult(
    Guid Id,
    string Title,
    string Description,
    StatusOnTask Status,
    TaskPriority Priority,
    string? AssignedTo,
    DateTime? DueDate,
    DateTime UpdatedAt
);