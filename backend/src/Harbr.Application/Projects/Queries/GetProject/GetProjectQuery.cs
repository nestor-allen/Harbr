using MediatR;

namespace Harbr.Application.Projects.Queries.GetProject;

public record GetProjectQuery(Guid ProjectId) : IRequest<ProjectDto>;