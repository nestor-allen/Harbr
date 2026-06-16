using Harbr.Application.Tenants.Commands.RegisterTenant;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Harbr.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Registers a new tenant with an admin account
    /// </summary>
    [HttpPost("register-tenant")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> RegisterTenant(
        [FromBody] RegisterTenantCommand command)
    {
        try
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
            when (ex.Message == "Subdomain is already taken")
        {
            return Conflict(new { message = ex.Message });
        }
    }
}