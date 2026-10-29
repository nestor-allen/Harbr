using Harbr.Domain.Enums;

namespace Harbr.Application.Tasks;

public record MyTaskDto(
    Guid Id,
    string Title,
    string Description,
    StatusOnTask Status,
    TaskPriority Priority,
    DateTime? DueDate,
    Guid ProjectId,
    bool IsOverdue
);