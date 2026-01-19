using Application.DTOs;
using Application.Features.Commands.Command;
using Application.Features.Queries.Query;
using Application.PipelineBehaviors;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Mini_ERP___Door___Window_Manufacturing_System.Controllers;

[Route("api/[controller]")]
[ApiController]
public class InvoiceController : ControllerBase
{
    private readonly IMediator _mediator;

    public InvoiceController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Merr të gjitha invoices (vetëm Manager).
    /// </summary>
    [HttpGet]
    [Route("[action]")]
    [Authorize(Roles = "Manager,Menager")]
    [ProducesResponseType(typeof(Result<List<InvoiceDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllInvoices(CancellationToken cancellationToken)
    {
        var query = new GetAllInvoicesQuery();
        var result = await _mediator.Send(query, cancellationToken);
        if (!result.IsSuccess)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    /// <summary>
    /// Gjenero një invoice për Order (vetëm Manager).
    /// </summary>
    [HttpPost]
    [Route("[action]")]
    [Authorize(Roles = "Manager,Menager")]
    [ProducesResponseType(typeof(Result<GenerateInvoiceResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<GenerateInvoiceResult>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GenerateInvoice([FromBody] GenerateInvoiceCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        if (!result.IsSuccess)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    /// <summary>
    /// Merr invoice details me linjat (vetëm Manager).
    /// </summary>
    [HttpGet]
    [Route("[action]/{invoiceId:guid}")]
    [Authorize(Roles = "Manager,Menager")]
    [ProducesResponseType(typeof(Result<InvoiceDetailsDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<InvoiceDetailsDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetInvoiceById(Guid invoiceId, CancellationToken cancellationToken)
    {
        var query = new GetInvoiceByIdQuery(invoiceId);
        var result = await _mediator.Send(query, cancellationToken);
        if (!result.IsSuccess)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }
}

