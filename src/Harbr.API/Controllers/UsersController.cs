using Harbr.Application.Users.Commands.UpdateUserRole;
using Harbr.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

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
}

public record UpdateRoleRequest(UserRole Role);