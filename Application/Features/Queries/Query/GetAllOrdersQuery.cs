using Application.DTOs;
using Application.PipelineBehaviors;
using MediatR;

namespace Application.Features.Queries.Query;

/// <summary>
/// Query për marrjen e të gjitha orders.
/// </summary>
public record GetAllOrdersQuery() : IRequest<Result<List<OrderDto>>>;
