using MediatR;

namespace Harbr.Application.Projects.Commands.DeleteProject;

public record DeleteProjectCommand(Guid Id) : IRequest;