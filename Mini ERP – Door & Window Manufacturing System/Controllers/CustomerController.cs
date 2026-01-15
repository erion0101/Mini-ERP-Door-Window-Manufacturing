using MediatR;
using Microsoft.AspNetCore.Mvc;
using Application.Features.Commands.Command;
using Application.DTOs;
using Application.PipelineBehaviors;

namespace Mini_ERP___Door___Window_Manufacturing_System.Controllers;

/// <summary>
/// Controller për Customer operations.
/// </summary>
[Route("api/[controller]")]
[ApiController]
public class CustomerController : ControllerBase
{
    private readonly IMediator _mediator;

    public CustomerController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Krijo një Customer të ri.
    /// </summary>
    [HttpPost]
    [Route("[action]")]
    [ProducesResponseType(typeof(Result<CreateCustomerResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<CreateCustomerResult>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateCustomer([FromBody] CreateCustomerCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        if (!result.IsSuccess)
        {
            return BadRequest(result);
        }
        return Ok(result);
    }
}
