using Application.DTOs;
using Application.PipelineBehaviors;
using MediatR;

namespace Application.Features.Commands.Command;

public record ApproveOrderCommand(
    Guid OrderId
) : IRequest<Result<ApproveOrderResult>>;

