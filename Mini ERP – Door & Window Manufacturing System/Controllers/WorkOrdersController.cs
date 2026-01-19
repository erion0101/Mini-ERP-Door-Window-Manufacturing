using Application.Features.Commands.Command;
using Application.DTOs;
using Application.PipelineBehaviors;
using Domain.Entites;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Application.Features.Queries.Query;

namespace Mini_ERP___Door___Window_Manufacturing_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WorkOrdersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public WorkOrdersController(IMediator mediator)
        {
            _mediator = mediator;
        }
        /// <summary>
        /// Krijo një WorkOrder për një OrderItem.
        /// WorkOrderNumber gjenerohet automatikisht.
        /// WorkOrder fillon me Status = Pending (materialet do të konsumohen kur StartWorkOrder quhet).
        /// </summary>
        [HttpPost("Create")]
        [Authorize(Roles = "Manager,Menager")]
        [ProducesResponseType(typeof(Result<CreateWorkOrderResult>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Result<CreateWorkOrderResult>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateWorkOrder([FromBody] CreateWorkOrderCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            if (!result.IsSuccess)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }

        /// <summary>
        /// Fillon WorkOrder dhe konsumon materialet nga stoku.
        /// WorkOrder duhet të jetë në status Pending.
        /// </summary>
        [HttpPost("Start")]
        [Authorize(Roles = "Manager,Menager")]
        [ProducesResponseType(typeof(Result<StartWorkOrderResult>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Result<StartWorkOrderResult>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> StartWorkOrder([FromBody] StartWorkOrderCommand request, CancellationToken cancellationToken)
        {
            if (request == null)
            {
                return BadRequest(Result<StartWorkOrderResult>.Failure("Request body is required."));
            }

            var result = await _mediator.Send(request, cancellationToken);
            if (!result.IsSuccess)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Merr të gjitha WorkOrders (Manager/Worker).
        /// </summary>
        [HttpGet]
        [Route("[action]")]
        [Authorize(Roles = "Manager,Menager,Worker")]
        [ProducesResponseType(typeof(Result<List<WorkOrderDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllWorkOrders(CancellationToken cancellationToken)
        {
            var query = new GetAllWorkOrdersQuery();
            var result = await _mediator.Send(query, cancellationToken);
            if (!result.IsSuccess)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }
        
    }
}
