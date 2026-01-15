using MediatR;
using Microsoft.AspNetCore.Mvc;
using Application.Features.Commands.Command;
using Application.DTOs;
using Application.PipelineBehaviors;

namespace Mini_ERP___Door___Window_Manufacturing_System.Controllers;

/// <summary>
/// Controller për MaterialCategory operations.
/// </summary>
[Route("api/[controller]")]
[ApiController]
public class MaterialCategoryController : ControllerBase
{
    private readonly IMediator _mediator;

    public MaterialCategoryController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("Create")]
    [ProducesResponseType(typeof(Result<CreateMaterialCategoryResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<CreateMaterialCategoryResult>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateMaterialCategory([FromBody] CreateMaterialCategoryCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        if (!result.IsSuccess)
        {
            return BadRequest(result);
        }
        return Ok(result);
    }
}
