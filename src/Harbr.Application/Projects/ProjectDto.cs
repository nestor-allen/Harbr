namespace Harbr.Application.Projects;

public record ProjectDto(
    Guid Id,
    string Name,
    string Description,
    DateTime CreatedAt,
    int TaskCount,
    int TodoCount,
    int InProgressCount,
    int DoneCount
);