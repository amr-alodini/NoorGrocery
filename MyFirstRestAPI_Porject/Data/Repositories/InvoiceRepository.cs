using Microsoft.EntityFrameworkCore;
using NoorGrocery.Api.Models;

namespace NoorGrocery.Api.Data.Repositories;

public class InvoiceRepository(AppDbContext db) : IInvoiceRepository
{
    public Task<Invoice?> GetByIdAsync(int id) =>
        db.Invoices.Include(x => x.Items).FirstOrDefaultAsync(x => x.Id == id);

    public Task<Invoice?> GetByIdempotencyKeyAsync(string key) =>
        db.Invoices.Include(x => x.Items).FirstOrDefaultAsync(x => x.IdempotencyKey == key);

    public async Task<(IReadOnlyList<Invoice> Items, int TotalCount)> GetPageAsync(string? customerName, int page, int pageSize)
    {
        var query = db.Invoices.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(customerName))
            query = query.Where(x => x.CustomerName.Contains(customerName.Trim()));

        var total = await query.CountAsync();
        var items = await query.Include(x => x.Items)
            .OrderByDescending(x => x.CreatedAtUtc).ThenByDescending(x => x.Id)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .ToListAsync();
        return (items, total);
    }

    public Task AddAsync(Invoice invoice) => db.Invoices.AddAsync(invoice).AsTask();
    public Task SaveChangesAsync() => db.SaveChangesAsync();

   
}
 