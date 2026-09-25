using Harbr.Application.Tasks.Queries.GetTasks;
using Harbr.Application.Tasks.Commands.CreateTask;
using Harbr.Application.Tasks.Commands.UpdateTask;
using Harbr.Application.Tasks.Commands.DeleteTask;
using Harbr.Application.Tasks.Commands.AssignTask;
using Harbr.Application.Tasks.Commands.UpdateTaskStatus;
using Harbr.Application.Tasks.Queries.GetMyTasks;
using Harbr.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Harbr.API.Controllers;

[ApiController]
[Route("api")]
[Authorize]
public class TasksController : ControllerBase
{
    private readonly IMediator _mediator;

    public TasksController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Returns all tasks for a project with optional filters
    /// </summary>
    [HttpGet("projects/{projectId}/tasks")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetTasks(
        Guid projectId,
        [FromQuery] StatusOnTask? status = null,
        [FromQuery] TaskPriority? priority = null,
        [FromQuery] string? assignedTo = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        try
        {
            var result = await _mediator.Send(new GetTasksQuery(
                projectId, status, priority, assignedTo, page, pageSize));
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Creates a new task in a project
    /// </summary>
    [HttpPost("projects/{projectId}/tasks")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CreateTask(
        Guid projectId,
        [FromBody] CreateTaskRequest request)
    {
        try
        {
            var command = new CreateTaskCommand(
                projectId,
                request.Title,
                request.Description,
                request.Priority,
                request.DueDate,
                request.AssignedTo);

            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetTasks), new { projectId }, result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Updates an existing task
    /// </summary>
    [HttpPut("projects/{projectId}/tasks/{taskId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateTask(
        Guid taskId,
        [FromBody] UpdateTaskRequest request)
    {
        try
        {
            var command = new UpdateTaskCommand(
                taskId,
                request.Title,
                request.Description,
                request.Priority,
                request.DueDate,
                request.AssignedTo);

            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Soft deletes a task
    /// </summary>
    [HttpDelete("projects/{projectId}/tasks/{taskId}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteTask(Guid taskId)
    {
        try
        {
            await _mediator.Send(new DeleteTaskCommand(taskId));
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Assigns a task to a user or removes the assignee
    /// </summary>
    [HttpPatch("tasks/{taskId}/assign")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AssignTask(
        Guid taskId,
        [FromBody] AssignTaskRequest request)
    {
        try
        {
            var command = new AssignTaskCommand(taskId, request.AssignedTo);
            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Updates the status of a task
    /// </summary>
    [HttpPatch("tasks/{taskId}/status")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateTaskStatus(
        Guid taskId,
        [FromBody] UpdateTaskStatusRequest request)
    {
        try
        {
            var command = new UpdateTaskStatusCommand(taskId, request.Status);
            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Returns all tasks assigned to the current user
    /// </summary>
    [HttpGet("tasks/mine")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMyTasks()
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var result = await _mediator.Send(new GetMyTasksQuery(userId));
        return Ok(result);
    }
}
public record CreateTaskRequest(
    string Title,
    string Description,
    TaskPriority Priority,
    DateTime? DueDate,
    string? AssignedTo);

public record UpdateTaskRequest(
    string Title,
    string Description,
    TaskPriority Priority,
    DateTime? DueDate,
    string? AssignedTo);

public record AssignTaskRequest(string? AssignedTo);
public record UpdateTaskStatusRequest(StatusOnTask Status);