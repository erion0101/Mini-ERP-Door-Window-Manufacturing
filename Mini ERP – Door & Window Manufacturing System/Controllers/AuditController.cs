using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Application.Features.Queries.Query;
using Application.DTOs;
using Application.PipelineBehaviors;

namespace Mini_ERP___Door___Window_Manufacturing_System.Controllers;

/// <summary>
/// Controller për Audit Log operations.
/// </summary>
[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Admin")]
public class AuditController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuditController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Merr të gjithë audit logs.
    /// </summary>
    [HttpGet]
    [Route("[action]")]
    [ProducesResponseType(typeof(Result<List<AuditLogDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllAuditLogs(CancellationToken cancellationToken)
    {
        var query = new GetAllAuditLogsQuery();
        var result = await _mediator.Send(query, cancellationToken);
        
        if (!result.IsSuccess)
        {
            return BadRequest(result);
        }
        
        return Ok(result);
    }
}
