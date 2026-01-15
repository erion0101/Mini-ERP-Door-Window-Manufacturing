using MediatR;
using Microsoft.AspNetCore.Mvc;
using Application.Features.Commands.Command;
using Application.Features.Queries.Query;
using Application.DTOs;
using Application.PipelineBehaviors;

namespace Mini_ERP___Door___Window_Manufacturing_System.Controllers;

/// <summary>
/// Controller për Order operations.
/// </summary>
[Route("api/[controller]")]
[ApiController]
public class OrderController : ControllerBase
{
    private readonly IMediator _mediator;

    public OrderController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Merr të gjithë orders.
    /// </summary>
    [HttpGet]
    [Route("[action]")]
    [ProducesResponseType(typeof(Result<List<OrderDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllOrders(CancellationToken cancellationToken)
    {
        var query = new GetAllOrdersQuery();
        var result = await _mediator.Send(query, cancellationToken);
        
        if (!result.IsSuccess)
        {
            return BadRequest(result);
        }
        
        return Ok(result);
    }

    /// <summary>
    /// Merr një Order me ID.
    /// </summary>
    [HttpGet]
    [Route("[action]/{orderId}")]
    [ProducesResponseType(typeof(Result<OrderDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<OrderDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetOrderById(Guid orderId, CancellationToken cancellationToken)
    {
        var query = new GetOrderByIdQuery(orderId);
        var result = await _mediator.Send(query, cancellationToken);
        
        if (!result.IsSuccess)
        {
            return BadRequest(result);
        }
        
        return Ok(result);
    }

    /// <summary>
    /// Krijo një Order të ri (porosi nga Customer).
    /// OrderNumber gjenerohet automatikisht.
    /// </summary>
    [HttpPost("Create")]
    [ProducesResponseType(typeof(Result<CreateOrderResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<CreateOrderResult>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        if (!result.IsSuccess)
        {
            return BadRequest(result);
        }
        return Ok(result);
    }

    /// <summary>
    /// Shto një OrderItem në Order (Product në porosi).
    /// Order.TotalAmount përditësohet automatikisht.
    /// </summary>
    [HttpPost("AddItem")]
    [ProducesResponseType(typeof(Result<CreateOrderItemResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<CreateOrderItemResult>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> AddOrderItem([FromBody] CreateOrderItemCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        if (!result.IsSuccess)
        {
            return BadRequest(result);
        }
        return Ok(result);
    }
}
