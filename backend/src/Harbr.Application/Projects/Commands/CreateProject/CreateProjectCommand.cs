using MediatR;

namespace Harbr.Application.Projects.Commands.CreateProject;

public record CreateProjectCommand(
    string Name,
    string Description
) : IRequest<CreateProjectResult>;

public record CreateProjectResult(
    Guid Id,
    string Name,
    string Description,
    DateTime CreatedAt
);