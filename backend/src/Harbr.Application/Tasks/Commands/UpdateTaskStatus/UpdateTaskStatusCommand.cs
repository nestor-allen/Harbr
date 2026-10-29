using Harbr.Domain.Enums;
using MediatR;

namespace Harbr.Application.Tasks.Commands.UpdateTaskStatus;

public record UpdateTaskStatusCommand(
    Guid TaskId,
    StatusOnTask Status
) : IRequest<UpdateTaskStatusResult>;

public record UpdateTaskStatusResult(
    Guid Id,
    string Title,
    StatusOnTask Status,
    DateTime UpdatedAt
);