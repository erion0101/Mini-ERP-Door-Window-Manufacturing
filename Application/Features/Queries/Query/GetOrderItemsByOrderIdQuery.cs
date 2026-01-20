using Application.DTOs;
using Application.PipelineBehaviors;
using MediatR;

namespace Application.Features.Queries.Query;

public record GetOrderItemsByOrderIdQuery(Guid OrderId) : IRequest<Result<List<OrderItemDto>>>;

