namespace NoorGrocery.Api.DTOs;

public record InvoiceResponseDto(
    int Id,
    string CustomerName,
    DateTime CreatedAtUtc,
    decimal Subtotal,
    decimal TaxRate,
    decimal TaxAmount,
    decimal Total,
    IReadOnlyList<InvoiceItemResponseDto> Items);

public record InvoiceItemResponseDto(
    int Id,
    string ItemName,
    int Quantity,
    decimal UnitPrice,
    decimal LineTotal);

public record PagedInvoicesResponseDto(
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages,
    IReadOnlyList<InvoiceResponseDto> Items);
