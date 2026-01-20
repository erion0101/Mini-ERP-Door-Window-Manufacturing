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

        /// <summary>
        /// Merr WorkOrders vetëm për Worker-in e loguar (EmployeeId merret nga JWT).
        /// </summary>
        [HttpGet]
        [Route("[action]")]
        [Authorize(Roles = "Worker")]
        [ProducesResponseType(typeof(Result<List<WorkOrderDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Result<List<WorkOrderDto>>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetMyWorkOrders(CancellationToken cancellationToken)
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var employeeId))
            {
                return BadRequest(Result<List<WorkOrderDto>>.Failure("Invalid user identity."));
            }

            var query = new GetMyWorkOrdersQuery(employeeId);
            var result = await _mediator.Send(query, cancellationToken);

            if (!result.IsSuccess)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Merr detajet e një WorkOrder (Product + Materials/BOM) për printim (Manager/Worker).
        /// </summary>
        [HttpGet]
        [Route("[action]/{workOrderId:guid}")]
        [Authorize(Roles = "Manager,Menager,Worker")]
        [ProducesResponseType(typeof(Result<WorkOrderDetailsDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Result<WorkOrderDetailsDto>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetWorkOrderDetails(Guid workOrderId, CancellationToken cancellationToken)
        {
            var query = new GetWorkOrderDetailsQuery(workOrderId);
            var result = await _mediator.Send(query, cancellationToken);

            if (!result.IsSuccess)
            {
                return BadRequest(result);
            }

            // Security: Worker mund të shohë vetëm WorkOrders të assign-ume te ai (EmployeeId).
            if (User.IsInRole("Worker"))
            {
                var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
                if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var employeeId))
                {
                    return BadRequest(Result<WorkOrderDetailsDto>.Failure("Invalid user identity."));
                }

                if (result.Value?.EmployeeId == null || result.Value.EmployeeId.Value != employeeId)
                {
                    return Forbid();
                }
            }

            return Ok(result);
        }

        /// <summary>
        /// Përditëson WorkOrder (Worker) - p.sh. Notes/ActualHours dhe opsionalisht status -> Done.
        /// </summary>
        [HttpPut("Update")]
        [Authorize(Roles = "Worker")]
        [ProducesResponseType(typeof(Result<UpdateWorkOrderResult>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Result<UpdateWorkOrderResult>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateWorkOrder([FromBody] UpdateWorkOrderCommand command, CancellationToken cancellationToken)
        {
            if (command == null)
            {
                return BadRequest(Result<UpdateWorkOrderResult>.Failure("Request body is required."));
            }

            var result = await _mediator.Send(command, cancellationToken);
            if (!result.IsSuccess)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }
        
    }
}
