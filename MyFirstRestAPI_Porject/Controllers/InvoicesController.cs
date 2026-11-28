using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NoorGrocery.Api.Data.Repositories;
using NoorGrocery.Api.DTOs;
using NoorGrocery.Api.Models;
using NoorGrocery.Api.Services;

namespace StudentApi.Api.Controllers;

[ApiController]
[Route("api/invoices")]
public class InvoicesController(IInvoiceRepository repository) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(InvoiceResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<InvoiceResponseDto>> Create([FromBody] CreateInvoiceRequest request, [FromHeader(Name = "Idempotency-Key")] string idempotencyKey)
    {
        var key = idempotencyKey?.Trim();

        if (string.IsNullOrWhiteSpace(key) || key.Length > 100)
            return BadRequest(new
            {
                message = "أرسل Idempotency-Key في header، بطول من 1 إلى 100 حرف."
            });

 

        var normalized = new
        {
            CustomerName = request.CustomerName.Trim(),
            Items = request.Items.Select(x => new { ItemName = x.ItemName.Trim(), x.Quantity, x.UnitPrice }).ToArray()
        };
        var json = JsonSerializer.Serialize(normalized);
        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(json)));

        var existing = await repository.GetByIdempotencyKeyAsync(key);
        if (existing is not null)
        {
            if (!string.Equals(existing.RequestHash, hash, StringComparison.Ordinal))
                return Conflict(new { message = "تم استخدام Idempotency-Key هذا لطلب مختلف." });
            return Ok(Map(existing));
        }

        var totals = InvoiceCalculator.CalculateTotals(request.Items.Select(x => (x.Quantity, x.UnitPrice)));
        var invoice = new Invoice
        {
            CustomerName = request.CustomerName.Trim(),
            CreatedAtUtc = DateTime.UtcNow,
            Subtotal = totals.Subtotal,
            TaxRate = InvoiceCalculator.TaxRate,
            TaxAmount = totals.TaxAmount,
            Total = totals.Total,
            IdempotencyKey = key,
            RequestHash = hash,
            Items = request.Items.Select(x => new InvoiceItem
            {
                ItemName = x.ItemName.Trim(),
                Quantity = x.Quantity,
                UnitPrice = x.UnitPrice,
                LineTotal = InvoiceCalculator.CalculateLineTotal(x.Quantity, x.UnitPrice)
            }).ToList()
        };

        await repository.AddAsync(invoice);
        try
        {
            await repository.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // Concurrent requests with the same key: unique DB index guarantees only one invoice.
            var concurrent = await repository.GetByIdempotencyKeyAsync(key);
            if (concurrent is not null && concurrent.RequestHash == hash)
                return Ok(Map(concurrent));
            //logger.LogWarning("Invoice insert conflict for idempotency key {Key}", key);
            return Conflict(new { message = "تعذر حفظ الفاتورة بسبب تعارض في المفتاح. أعد المحاولة بمفتاح جديد." });
        }

        return CreatedAtAction(nameof(GetById), new { id = invoice.Id }, Map(invoice));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(InvoiceResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<InvoiceResponseDto>> GetById(int id)
    {
        var invoice = await repository.GetByIdAsync(id);
        return invoice is null ? NotFound(new { message = $"الفاتورة رقم {id} غير موجودة." }) : Ok(Map(invoice));
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedInvoicesResponseDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedInvoicesResponseDto>> GetAll(
        [FromQuery] string? customerName,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        if (page < 1) return BadRequest(new { message = "page يجب أن يكون 1 أو أكبر." });
        if (pageSize is < 1 or > 100) return BadRequest(new { message = "pageSize يجب أن يكون بين 1 و100." });

        var result = await repository.GetPageAsync(customerName, page, pageSize);
        var pages = (int)Math.Ceiling(result.TotalCount / (double)pageSize);
        return Ok(new PagedInvoicesResponseDto(page, pageSize, result.TotalCount, pages, result.Items.Select(Map).ToList()));
    }

    private static InvoiceResponseDto Map(Invoice invoice) => new(
        invoice.Id, invoice.CustomerName, invoice.CreatedAtUtc, invoice.Subtotal, invoice.TaxRate,
        invoice.TaxAmount, invoice.Total,
        invoice.Items.Select(x => new InvoiceItemResponseDto(x.Id, x.ItemName, x.Quantity, x.UnitPrice, x.LineTotal)).ToList());
}
