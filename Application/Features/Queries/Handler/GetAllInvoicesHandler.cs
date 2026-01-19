using Application.DTOs;
using Application.Features.Queries.Query;
using Application.PipelineBehaviors;
using Infrastruction.dbContext;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Queries.Handler;

public class GetAllInvoicesHandler : IRequestHandler<GetAllInvoicesQuery, Result<List<InvoiceDto>>>
{
    private readonly ApplicationDbContext _context;

    public GetAllInvoicesHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<InvoiceDto>>> Handle(GetAllInvoicesQuery request, CancellationToken cancellationToken)
    {
        var invoices = await _context.Invoices
            .Include(i => i.Order)
            .Include(i => i.Customer)
            .OrderByDescending(i => i.InvoiceDate)
            .ToListAsync(cancellationToken);

        var dtos = invoices.Select(i => new InvoiceDto
        {
            Id = i.Id,
            InvoiceNumber = i.InvoiceNumber,
            OrderId = i.OrderId,
            OrderNumber = i.Order?.OrderNumber ?? string.Empty,
            CustomerId = i.CustomerId,
            CustomerName = i.Customer?.Name ?? string.Empty,
            InvoiceDate = i.InvoiceDate,
            DueDate = i.DueDate,
            SubTotal = i.SubTotal,
            TaxAmount = i.TaxAmount,
            DiscountAmount = i.DiscountAmount,
            TotalAmount = i.TotalAmount,
            PaidAmount = i.PaidAmount,
            BalanceAmount = i.BalanceAmount,
            PaymentStatus = i.PaymentStatus,
            CreatedAt = i.CreatedAt
        }).ToList();

        return Result<List<InvoiceDto>>.Success(dtos);
    }
}

