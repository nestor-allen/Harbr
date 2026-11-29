using Harbr.Application.Projects.Queries.GetProjects;
using Harbr.Application.Projects.Commands.CreateProject;
using Harbr.Application.Projects.Commands.UpdateProject;
using Harbr.Application.Projects.Commands.DeleteProject;
using Harbr.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Harbr.Application.Projects.Queries.GetProject;

namespace Harbr.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProjectsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProjectsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProject(Guid id)
    {
        var result = await _mediator.Send(new GetProjectQuery(id));
        return Ok(result);
    }

    /// <summary>
    /// Returns a paginated list of projects for the current tenant
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetProjects(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var result = await _mediator.Send(new GetProjectsQuery(page, pageSize));
        return Ok(result);
    }

    /// <summary>
    /// Creates a new project for the current tenant
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> CreateProject(
        [FromBody] CreateProjectCommand command)
    {
        var currentRole = User.FindFirst("role")?.Value;
        if (currentRole == UserRole.Member.ToString())
            return Forbid();

        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetProjects), new { }, result);
    }

    /// <summary>
    /// Updates an existing project
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateProject(
        Guid id,
        [FromBody] UpdateProjectRequest request)
    {
        var currentRole = User.FindFirst("role")?.Value;
        if (currentRole == UserRole.Member.ToString())
            return Forbid();

        var command = new UpdateProjectCommand(id, request.Name, request.Description);
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    /// <summary>
    /// Soft deletes a project and all its tasks
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteProject(Guid id)
    {
        var currentRole = User.FindFirst("role")?.Value;
        if (currentRole == UserRole.Member.ToString())
            return Forbid();
            
        await _mediator.Send(new DeleteProjectCommand(id));
        return NoContent();
    }
}
public record UpdateProjectRequest(string Name, string Description);