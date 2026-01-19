using Application.DTOs;
using Application.PipelineBehaviors;
using MediatR;

namespace Application.Features.Queries.Query;

public record GetInvoiceByIdQuery(Guid InvoiceId) : IRequest<Result<InvoiceDetailsDto>>;

