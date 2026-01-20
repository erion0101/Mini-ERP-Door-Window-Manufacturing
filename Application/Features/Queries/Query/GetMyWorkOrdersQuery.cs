using Application.DTOs;
using Application.PipelineBehaviors;
using MediatR;

namespace Application.Features.Queries.Query;

public record GetMyWorkOrdersQuery(Guid EmployeeId) : IRequest<Result<List<WorkOrderDto>>>;

