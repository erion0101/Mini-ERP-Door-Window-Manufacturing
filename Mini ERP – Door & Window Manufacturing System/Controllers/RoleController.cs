using MediatR;
using Microsoft.AspNetCore.Mvc;
using Application.Features.Commands.Command;

namespace Mini_ERP___Door___Window_Manufacturing_System.Controllers;

/// <summary>
/// Controller për menaxhimin e role-ve.
/// </summary>
[Route("api/[controller]")]
[ApiController]
public class RoleController : ControllerBase
{
    private readonly IMediator _mediator;

    public RoleController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Krijon një role të re në AspNetRoles tabelë.
    /// </summary>
    /// <param name="request">CreateRoleCommand me RoleName dhe Description (opsionale)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>CreateRoleResult me RoleId, RoleName dhe Message</returns>
    [HttpPost]
    [Route("[action]")]
    public async Task<IActionResult> CreateRole(CreateRoleCommand request, CancellationToken cancellationToken)
    {
        var command = new CreateRoleCommand(
            RoleName: request.RoleName,
            Description: request.Description
        );

        var result = await _mediator.Send(command, cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(result.Error);

        return Ok(result.Value);
    }
}
