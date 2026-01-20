using Application.DTOs;
using Application.PipelineBehaviors;
using MediatR;

namespace Application.Features.Queries.Query;

public record GetWorkOrderDetailsQuery(Guid WorkOrderId) : IRequest<Result<WorkOrderDetailsDto>>;

