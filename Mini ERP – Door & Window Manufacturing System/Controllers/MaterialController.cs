using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Application.Features.Commands.Command;
using Application.Features.Queries.Query;
using Application.DTOs;
using Application.PipelineBehaviors;

namespace Mini_ERP___Door___Window_Manufacturing_System.Controllers;

/// <summary>
/// Controller për Material operations.
/// </summary>
[Route("api/[controller]")]
[ApiController]
public class MaterialController : ControllerBase
{
    private readonly IMediator _mediator;

    public MaterialController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Merr të gjitha materialet.
    /// </summary>
    [HttpGet]
    [Route("[action]")]
    [Authorize(Roles = "Admin,Manager,Menager")]
    [ProducesResponseType(typeof(Result<List<MaterialDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllMaterials(CancellationToken cancellationToken)
    {
        var query = new GetAllMaterialsQuery();
        var result = await _mediator.Send(query, cancellationToken);
        
        if (!result.IsSuccess)
        {
            return BadRequest(result);
        }
        
        return Ok(result);
    }
   
    [HttpPost]
    [Route("[action]")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(Result<CreateMaterialResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<CreateMaterialResult>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateMaterial([FromBody] CreateMaterialCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        if (!result.IsSuccess)
        {
            return BadRequest(result);
        }
        return Ok(result);
    }

    /// <summary>
    /// Përditëso një Material ekzistues.
    /// </summary>
    [HttpPut]
    [Route("[action]")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(Result<UpdateMaterialResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<UpdateMaterialResult>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateMaterial([FromBody] UpdateMaterialCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        if (!result.IsSuccess)
        {
            return BadRequest(result);
        }
        return Ok(result);
    }

    /// <summary>
    /// Krijo një StockTransaction (shtim ose zbritje stock).
    /// </summary>
    [HttpPost]
    [Route("[action]")]
    [Authorize(Roles = "Manager,Menager")]
    [ProducesResponseType(typeof(Result<CreateStockTransactionResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<CreateStockTransactionResult>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateStockTransaction([FromBody] CreateStockTransactionCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        if (!result.IsSuccess)
        {
            return BadRequest(result);
        }
        return Ok(result);
    }
}
