using MediatR;
using Microsoft.AspNetCore.Mvc;
using Application.Features.Commands.Command;
using Application.DTOs;
using Application.PipelineBehaviors;

namespace Mini_ERP___Door___Window_Manufacturing_System.Controllers;

/// <summary>
/// Controller për Product operations.
/// </summary>
[Route("api/[controller]")]
[ApiController]
public class ProductController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProductController(IMediator mediator)
    {
        _mediator = mediator;
    }

    
    [HttpPost("Create")]
    [ProducesResponseType(typeof(Result<CreateProductResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<CreateProductResult>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateProduct([FromBody] CreateProductCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        if (!result.IsSuccess)
        {
            return BadRequest(result);
        }
        return Ok(result);
    }
}
