using Harbr.Application.Users.Commands.UpdateUserRole;
using Harbr.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Harbr.Application.Users.Commands.InviteUser;
using Harbr.Application.Users.Commands.AcceptInvite;
using Harbr.Application.Users.Queries.GetUsers;

namespace Harbr.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IMediator _mediator;

    public UsersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Updates the role of a user within the current tenant
    /// </summary>
    [HttpPatch("{userId}/role")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateUserRole(
        string userId,
        [FromBody] UpdateRoleRequest request)
    {
        // Only Owners can change roles
        var currentRole = User.FindFirst("role")?.Value;
        if (currentRole != UserRole.Owner.ToString())
            return Forbid();

        try
        {
            var command = new UpdateUserRoleCommand(userId, request.Role);
            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Invites a user to the current tenant by email
    /// </summary>
    [HttpPost("invite")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> InviteUser([FromBody] InviteUserCommand command)
    {
        var currentRole = User.FindFirst("role")?.Value;
        if (currentRole != UserRole.Owner.ToString() &&
            currentRole != UserRole.Admin.ToString())
            return Forbid();

        try
        {    
            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new {message = ex.Message });
        }
    }

    /// <summary>
    /// Accepts an invite and creates a new user account
    /// </summary>
    [HttpPost("accept-invite")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AcceptInvite([FromBody] AcceptInviteCommand command)
    {
        try
        {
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
    /// Returns all users in the current tenant
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetUsers()
    {
        var result = await _mediator.Send(new GetUsersQuery());
        return Ok(result);
    }
}

public record UpdateRoleRequest(UserRole Role);
