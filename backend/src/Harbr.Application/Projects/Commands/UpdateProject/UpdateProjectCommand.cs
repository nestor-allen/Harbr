using MediatR;

namespace Harbr.Application.Projects.Commands.UpdateProject;

public record UpdateProjectCommand(
    Guid Id,
    string Name,
    string Description
) : IRequest<UpdateProjectResult>;

public record UpdateProjectResult(
    Guid Id,
    string Name,
    string Description,
    DateTime UpdatedAt
);