using NoorGrocery.Api.Models;

namespace NoorGrocery.Api.Data.Repositories;

public interface IInvoiceRepository
{
    Task<Invoice?> GetByIdAsync(int id);
    Task<Invoice?> GetByIdempotencyKeyAsync(string key);
    Task<(IReadOnlyList<Invoice> Items, int TotalCount)> GetPageAsync(string? customerName, int page, int pageSize);
    Task AddAsync(Invoice invoice);
    Task SaveChangesAsync();
}
