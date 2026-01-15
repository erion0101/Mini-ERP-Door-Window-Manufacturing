using Application.DTOs;
using Application.PipelineBehaviors;
using MediatR;

namespace Application.Features.Queries.Query;

/// <summary>
/// Query për marrjen e një Order me ID.
/// </summary>
public record GetOrderByIdQuery(Guid OrderId) : IRequest<Result<OrderDto>>;
