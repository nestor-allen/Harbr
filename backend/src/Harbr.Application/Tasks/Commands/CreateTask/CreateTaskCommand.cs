using Harbr.Domain.Enums;
using MediatR;

namespace Harbr.Application.Tasks.Commands.CreateTask;

public record CreateTaskCommand(
    Guid ProjectId,
    string Title,
    string Description,
    TaskPriority Priority,
    DateTime? DueDate,
    string? AssignedTo
) : IRequest<CreateTaskResult>;

public record CreateTaskResult(
    Guid Id,
    string Title,
    string Description,
    StatusOnTask Status,
    TaskPriority Priority,
    string? AssignedTo,
    DateTime? DueDate,
    DateTime CreatedAt
);