using Harbr.Domain.Enums;

namespace Harbr.Application.Tasks;

public record TaskDto(
    Guid Id,
    string Title,
    string Description,
    StatusOnTask Status,
    TaskPriority Priority,
    string? AssignedTo,
    DateTime? DueDate,
    bool IsCompleted,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    Guid ProjectId
);