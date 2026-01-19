using Application.DTOs;
using Application.Features.Queries.Query;
using Application.PipelineBehaviors;
using Infrastruction.dbContext;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Queries.Handler;

public class GetInvoiceByIdHandler : IRequestHandler<GetInvoiceByIdQuery, Result<InvoiceDetailsDto>>
{
    private readonly ApplicationDbContext _context;

    public GetInvoiceByIdHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<InvoiceDetailsDto>> Handle(GetInvoiceByIdQuery request, CancellationToken cancellationToken)
    {
        var invoice = await _context.Invoices
            .Include(i => i.Order)
                .ThenInclude(o => o.Customer)
            .FirstOrDefaultAsync(i => i.Id == request.InvoiceId, cancellationToken);

        if (invoice == null)
        {
            return Result<InvoiceDetailsDto>.Failure($"Invoice me ID '{request.InvoiceId}' nuk u gjet.");
        }

        // Load order items for invoice lines
        var orderItems = await _context.OrderItems
            .Include(oi => oi.Product)
            .Where(oi => oi.OrderId == invoice.OrderId)
            .OrderBy(oi => oi.CreatedAt)
            .ToListAsync(cancellationToken);

        var dto = new InvoiceDetailsDto
        {
            Id = invoice.Id,
            InvoiceNumber = invoice.InvoiceNumber,
            InvoiceDate = invoice.InvoiceDate,
            DueDate = invoice.DueDate,
            OrderId = invoice.OrderId,
            OrderNumber = invoice.Order?.OrderNumber ?? string.Empty,
            CustomerId = invoice.CustomerId,
            CustomerName = invoice.Order?.Customer?.Name ?? string.Empty,
            CustomerEmail = invoice.Order?.Customer?.Email,
            CustomerAddress = invoice.Order?.Customer?.Address,
            SubTotal = invoice.SubTotal,
            TaxAmount = invoice.TaxAmount,
            DiscountAmount = invoice.DiscountAmount,
            TotalAmount = invoice.TotalAmount,
            PaidAmount = invoice.PaidAmount,
            BalanceAmount = invoice.BalanceAmount,
            PaymentStatus = invoice.PaymentStatus,
            Notes = invoice.Notes,
            Lines = new List<InvoiceLineDto>()
        };

        var lineNo = 1;
        foreach (var oi in orderItems)
        {
            dto.Lines.Add(new InvoiceLineDto
            {
                LineNo = lineNo++,
                Item = "Product",
                Description = $"{oi.Product?.Name ?? "Product"} ({oi.Product?.Code ?? "N/A"})",
                UnitPrice = oi.UnitPrice,
                Quantity = oi.Quantity,
                Amount = oi.TotalAmount
            });
        }

        // Add discount line if applicable (for visual parity with typical invoice layouts)
        if (dto.DiscountAmount > 0)
        {
            dto.Lines.Add(new InvoiceLineDto
            {
                LineNo = lineNo,
                Item = "Discount",
                Description = "Order discount",
                UnitPrice = -dto.DiscountAmount,
                Quantity = 1,
                Amount = -dto.DiscountAmount
            });
        }

        return Result<InvoiceDetailsDto>.Success(dto);
    }
}

