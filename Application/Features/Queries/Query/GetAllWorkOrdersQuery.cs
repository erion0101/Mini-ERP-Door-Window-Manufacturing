using Application.DTOs;
using Application.PipelineBehaviors;
using MediatR;

namespace Application.Features.Queries.Query;

public record GetAllWorkOrdersQuery() : IRequest<Result<List<WorkOrderDto>>>;

