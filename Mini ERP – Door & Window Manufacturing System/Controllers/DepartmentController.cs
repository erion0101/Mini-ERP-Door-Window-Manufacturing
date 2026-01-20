using Application.DTOs;
using Application.Features.Queries.Query;
using Application.PipelineBehaviors;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Mini_ERP___Door___Window_Manufacturing_System.Controllers;

[Route("api/[controller]")]
[ApiController]
public class DepartmentController : ControllerBase
{
    private readonly IMediator _mediator;

    public DepartmentController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Merr të gjitha departamentet (Admin/Manager).
    /// </summary>
    [HttpGet]
    [Route("[action]")]
    [Authorize(Roles = "Admin,Manager,Menager")]
    [ProducesResponseType(typeof(Result<List<DepartmentDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllDepartments(CancellationToken cancellationToken)
    {
        var query = new GetAllDepartmentsQuery(OnlyActive: true);
        var result = await _mediator.Send(query, cancellationToken);

        if (!result.IsSuccess)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }
}

