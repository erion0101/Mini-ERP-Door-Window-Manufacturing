using Application.DTOs;
using Application.Features.Commands.Command;
using Application.PipelineBehaviors;
using Application.Services.IService;
using Domain.Entites;
using Infrastruction.dbContext;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Commands.Handler;

public class GenerateInvoiceHandler : IRequestHandler<GenerateInvoiceCommand, Result<GenerateInvoiceResult>>
{
    private readonly ApplicationDbContext _context;
    private readonly IAuditLogService _auditLogService;

    public GenerateInvoiceHandler(ApplicationDbContext context, IAuditLogService auditLogService)
    {
        _context = context;
        _auditLogService = auditLogService;
    }

    public async Task<Result<GenerateInvoiceResult>> Handle(GenerateInvoiceCommand request, CancellationToken cancellationToken)
    {
        var order = await _context.Orders
            .Include(o => o.Customer)
            .FirstOrDefaultAsync(o => o.Id == request.OrderId, cancellationToken);

        if (order == null)
        {
            return Result<GenerateInvoiceResult>.Failure($"Order me ID '{request.OrderId}' nuk u gjet.");
        }

        // Idempotent behavior: if invoice already exists for this order, return it.
        var existingInvoice = await _context.Invoices
            .FirstOrDefaultAsync(i => i.OrderId == request.OrderId, cancellationToken);

        if (existingInvoice != null)
        {
            var existingResult = new GenerateInvoiceResult(
                InvoiceId: existingInvoice.Id,
                InvoiceNumber: existingInvoice.InvoiceNumber,
                OrderId: existingInvoice.OrderId,
                Message: $"Invoice për Order '{order.OrderNumber}' ekziston tashmë ({existingInvoice.InvoiceNumber})."
            );

            return Result<GenerateInvoiceResult>.Success(existingResult);
        }

        if (order.Customer == null)
        {
            return Result<GenerateInvoiceResult>.Failure($"Customer nuk u gjet për Order '{order.OrderNumber}'.");
        }

        var invoiceNumber = $"INV-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";
        var invoiceDate = DateTime.UtcNow;
        var dueDate = request.DueDate ?? invoiceDate.AddDays(30);

        var invoice = new Invoice
        {
            Id = Guid.NewGuid(),
            InvoiceNumber = invoiceNumber,
            OrderId = order.Id,
            CustomerId = order.CustomerId,
            InvoiceDate = invoiceDate,
            DueDate = dueDate,
            SubTotal = order.SubTotal,
            TaxAmount = order.TaxAmount,
            DiscountAmount = order.DiscountAmount,
            TotalAmount = order.TotalAmount,
            PaidAmount = 0,
            BalanceAmount = order.TotalAmount,
            PaymentStatus = "Pending",
            Notes = request.Notes,
            CreatedAt = DateTime.UtcNow
        };

        await _context.Invoices.AddAsync(invoice, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        await _auditLogService.LogActionAsync(
            entityName: "Invoice",
            entityId: invoice.Id.ToString(),
            action: "Create",
            description: $"Invoice '{invoice.InvoiceNumber}' u gjenerua për Order '{order.OrderNumber}'. Total: {invoice.TotalAmount:F2}",
            newValues: new
            {
                invoice.Id,
                invoice.InvoiceNumber,
                invoice.OrderId,
                OrderNumber = order.OrderNumber,
                invoice.CustomerId,
                CustomerName = order.Customer.Name,
                invoice.TotalAmount,
                invoice.DueDate
            },
            cancellationToken: cancellationToken
        );

        var result = new GenerateInvoiceResult(
            InvoiceId: invoice.Id,
            InvoiceNumber: invoice.InvoiceNumber,
            OrderId: invoice.OrderId,
            Message: $"Invoice '{invoice.InvoiceNumber}' u gjenerua me sukses për Order '{order.OrderNumber}'."
        );

        return Result<GenerateInvoiceResult>.Success(result);
    }
}

