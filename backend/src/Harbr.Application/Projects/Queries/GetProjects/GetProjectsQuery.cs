using MediatR;

namespace Harbr.Application.Projects.Queries.GetProjects;

public record GetProjectsQuery(
    int Page = 1,
    int PageSize = 20
) : IRequest<GetProjectsResult>;

public record GetProjectsResult(
    IEnumerable<ProjectDto> Projects,
    int TotalCount,
    int Page,
    int PageSize
);