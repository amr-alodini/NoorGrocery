//using Microsoft.EntityFrameworkCore;
//using NoorGrocery.Api.Models;

//namespace NoorGrocery.Api.Data;

//public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
//{
//    public DbSet<Invoice> Invoices => Set<Invoice>();
//    public DbSet<InvoiceItem> InvoiceItems => Set<InvoiceItem>();

//    protected override void OnModelCreating(ModelBuilder modelBuilder)
//    {
//        modelBuilder.Entity<Invoice>(entity =>
//        {
//            entity.ToTable("Invoices");
//            entity.HasKey(x => x.Id);
//            entity.Property(x => x.CustomerName).HasMaxLength(150).IsRequired();
//            entity.Property(x => x.CreatedAtUtc).IsRequired();
//            entity.Property(x => x.Subtotal).HasPrecision(18, 2);
//            entity.Property(x => x.TaxRate).HasPrecision(5, 4);
//            entity.Property(x => x.TaxAmount).HasPrecision(18, 2);
//            entity.Property(x => x.Total).HasPrecision(18, 2);
//            entity.Property(x => x.IdempotencyKey).HasMaxLength(100).IsRequired();
//            entity.Property(x => x.RequestHash).HasMaxLength(64).IsRequired();
//            entity.HasIndex(x => x.IdempotencyKey).IsUnique();
//            entity.HasMany(x => x.Items).WithOne(x => x.Invoice)
//                .HasForeignKey(x => x.InvoiceId).OnDelete(DeleteBehavior.Cascade);

//        });

//        modelBuilder.Entity<InvoiceItem>(entity =>
//        {
//            entity.ToTable("InvoiceItems");
//            entity.HasKey(x => x.Id);
//            entity.Property(x => x.ItemName).HasMaxLength(150).IsRequired();
//            entity.Property(x => x.UnitPrice).HasPrecision(18, 2);
//            entity.Property(x => x.LineTotal).HasPrecision(18, 2);
//            entity.HasCheckConstraint("CK_InvoiceItems_Quantity_Positive", "[Quantity] > 0");
//            entity.HasCheckConstraint("CK_InvoiceItems_UnitPrice_Positive", "[UnitPrice] > 0");



//        });






//    }


//}

using Microsoft.EntityFrameworkCore;
using NoorGrocery.Api.Models;

namespace NoorGrocery.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<InvoiceItem> InvoiceItems => Set<InvoiceItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Invoice>(entity =>
        {
            entity.ToTable("Invoices");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.CustomerName).HasMaxLength(150).IsRequired();
            entity.Property(x => x.CreatedAtUtc).IsRequired();
            entity.Property(x => x.Subtotal).HasPrecision(18, 2);
            entity.Property(x => x.TaxRate).HasPrecision(5, 4);
            entity.Property(x => x.TaxAmount).HasPrecision(18, 2);
            entity.Property(x => x.Total).HasPrecision(18, 2);
            entity.Property(x => x.IdempotencyKey).HasMaxLength(100).IsRequired();
            entity.Property(x => x.RequestHash).HasMaxLength(64).IsRequired();
            entity.HasIndex(x => x.IdempotencyKey).IsUnique();

            entity.HasMany(x => x.Items)
                .WithOne(x => x.Invoice)
                .HasForeignKey(x => x.InvoiceId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<InvoiceItem>(entity =>
        {
            entity.ToTable("InvoiceItems");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.ItemName).HasMaxLength(150).IsRequired();
            entity.Property(x => x.UnitPrice).HasPrecision(18, 2);
            entity.Property(x => x.LineTotal).HasPrecision(18, 2);

            entity.HasCheckConstraint(
                "CK_InvoiceItems_Quantity_Positive", "[Quantity] > 0");

            entity.HasCheckConstraint(
                "CK_InvoiceItems_UnitPrice_Positive", "[UnitPrice] > 0");
        });

        // Seed Invoices
        modelBuilder.Entity<Invoice>().HasData(
            new Invoice { Id = 1, CustomerName = "أحمد محمد", CreatedAtUtc = new DateTime(2026, 11, 20), Subtotal = 53m, TaxRate = 0.05m, TaxAmount = 2.65m, Total = 55.65m, IdempotencyKey = "seed-invoice-001", RequestHash = "seed-hash-001" },
            new Invoice { Id = 2, CustomerName = "محمد علي", CreatedAtUtc = new DateTime(2026, 11, 21), Subtotal = 32m, TaxRate = 0.05m, TaxAmount = 1.60m, Total = 33.60m, IdempotencyKey = "seed-invoice-002", RequestHash = "seed-hash-002" },
            new Invoice { Id = 3, CustomerName = "خالد حسن", CreatedAtUtc = new DateTime(2026, 11, 22), Subtotal = 42m, TaxRate = 0.05m, TaxAmount = 2.10m, Total = 44.10m, IdempotencyKey = "seed-invoice-003", RequestHash = "seed-hash-003" },
            new Invoice { Id = 4, CustomerName = "عبدالله صالح", CreatedAtUtc = new DateTime(2026, 11, 23), Subtotal = 73m, TaxRate = 0.05m, TaxAmount = 3.65m, Total = 76.65m, IdempotencyKey = "seed-invoice-004", RequestHash = "seed-hash-004" },
            new Invoice { Id = 5, CustomerName = "سامي أحمد", CreatedAtUtc = new DateTime(2026, 11, 24), Subtotal = 39m, TaxRate = 0.05m, TaxAmount = 1.95m, Total = 40.95m, IdempotencyKey = "seed-invoice-005", RequestHash = "seed-hash-005" },
            new Invoice { Id = 6, CustomerName = "ياسر علي", CreatedAtUtc = new DateTime(2026, 11, 25), Subtotal = 36m, TaxRate = 0.05m, TaxAmount = 1.80m, Total = 37.80m, IdempotencyKey = "seed-invoice-006", RequestHash = "seed-hash-006" },
            new Invoice { Id = 7, CustomerName = "فهد محمد", CreatedAtUtc = new DateTime(2026, 11, 26), Subtotal = 39m, TaxRate = 0.05m, TaxAmount = 1.95m, Total = 40.95m, IdempotencyKey = "seed-invoice-007", RequestHash = "seed-hash-007" },
            new Invoice { Id = 8, CustomerName = "إبراهيم حسن", CreatedAtUtc = new DateTime(2026, 11, 27), Subtotal = 61m, TaxRate = 0.05m, TaxAmount = 3.05m, Total = 64.05m, IdempotencyKey = "seed-invoice-008", RequestHash = "seed-hash-008" },
            new Invoice { Id = 9, CustomerName = "مازن عبدالله", CreatedAtUtc = new DateTime(2026, 11, 28), Subtotal = 26m, TaxRate = 0.05m, TaxAmount = 1.30m, Total = 27.30m, IdempotencyKey = "seed-invoice-009", RequestHash = "seed-hash-009" },
            new Invoice { Id = 10, CustomerName = "عمار صالح", CreatedAtUtc = new DateTime(2026, 11, 28), Subtotal = 32m, TaxRate = 0.05m, TaxAmount = 1.60m, Total = 33.60m, IdempotencyKey = "seed-invoice-010", RequestHash = "seed-hash-010" }
        );

        // Seed Invoice Items
        modelBuilder.Entity<InvoiceItem>().HasData(
            new InvoiceItem { Id = 1, InvoiceId = 1, ItemName = "أرز", Quantity = 2, UnitPrice = 15m, LineTotal = 30m },
            new InvoiceItem { Id = 2, InvoiceId = 1, ItemName = "زيت", Quantity = 1, UnitPrice = 8m, LineTotal = 8m },
            new InvoiceItem { Id = 3, InvoiceId = 1, ItemName = "سكر", Quantity = 3, UnitPrice = 5m, LineTotal = 15m },

            new InvoiceItem { Id = 4, InvoiceId = 2, ItemName = "حليب", Quantity = 2, UnitPrice = 4m, LineTotal = 8m },
            new InvoiceItem { Id = 5, InvoiceId = 2, ItemName = "خبز", Quantity = 5, UnitPrice = 2m, LineTotal = 10m },
            new InvoiceItem { Id = 6, InvoiceId = 2, ItemName = "جبن", Quantity = 1, UnitPrice = 14m, LineTotal = 14m },

            new InvoiceItem { Id = 7, InvoiceId = 3, ItemName = "دقيق", Quantity = 2, UnitPrice = 10m, LineTotal = 20m },
            new InvoiceItem { Id = 8, InvoiceId = 3, ItemName = "سكر", Quantity = 2, UnitPrice = 5m, LineTotal = 10m },
            new InvoiceItem { Id = 9, InvoiceId = 3, ItemName = "شاي", Quantity = 1, UnitPrice = 12m, LineTotal = 12m },

            new InvoiceItem { Id = 10, InvoiceId = 4, ItemName = "أرز", Quantity = 3, UnitPrice = 15m, LineTotal = 45m },
            new InvoiceItem { Id = 11, InvoiceId = 4, ItemName = "دجاج", Quantity = 1, UnitPrice = 20m, LineTotal = 20m },
            new InvoiceItem { Id = 12, InvoiceId = 4, ItemName = "زيت", Quantity = 1, UnitPrice = 8m, LineTotal = 8m },

            new InvoiceItem { Id = 13, InvoiceId = 5, ItemName = "عصير", Quantity = 3, UnitPrice = 5m, LineTotal = 15m },
            new InvoiceItem { Id = 14, InvoiceId = 5, ItemName = "بسكويت", Quantity = 2, UnitPrice = 6m, LineTotal = 12m },
            new InvoiceItem { Id = 15, InvoiceId = 5, ItemName = "حليب", Quantity = 3, UnitPrice = 4m, LineTotal = 12m },

            new InvoiceItem { Id = 16, InvoiceId = 6, ItemName = "بيض", Quantity = 2, UnitPrice = 8m, LineTotal = 16m },
            new InvoiceItem { Id = 17, InvoiceId = 6, ItemName = "جبن", Quantity = 1, UnitPrice = 12m, LineTotal = 12m },
            new InvoiceItem { Id = 18, InvoiceId = 6, ItemName = "خبز", Quantity = 4, UnitPrice = 2m, LineTotal = 8m },

            new InvoiceItem { Id = 19, InvoiceId = 7, ItemName = "شاي", Quantity = 2, UnitPrice = 7m, LineTotal = 14m },
            new InvoiceItem { Id = 20, InvoiceId = 7, ItemName = "قهوة", Quantity = 1, UnitPrice = 15m, LineTotal = 15m },
            new InvoiceItem { Id = 21, InvoiceId = 7, ItemName = "سكر", Quantity = 2, UnitPrice = 5m, LineTotal = 10m },

            new InvoiceItem { Id = 22, InvoiceId = 8, ItemName = "دقيق", Quantity = 3, UnitPrice = 10m, LineTotal = 30m },
            new InvoiceItem { Id = 23, InvoiceId = 8, ItemName = "زيت", Quantity = 2, UnitPrice = 8m, LineTotal = 16m },
            new InvoiceItem { Id = 24, InvoiceId = 8, ItemName = "أرز", Quantity = 1, UnitPrice = 15m, LineTotal = 15m },

            new InvoiceItem { Id = 25, InvoiceId = 9, ItemName = "تفاح", Quantity = 3, UnitPrice = 4m, LineTotal = 12m },
            new InvoiceItem { Id = 26, InvoiceId = 9, ItemName = "موز", Quantity = 2, UnitPrice = 3m, LineTotal = 6m },
            new InvoiceItem { Id = 27, InvoiceId = 9, ItemName = "برتقال", Quantity = 4, UnitPrice = 2m, LineTotal = 8m },

            new InvoiceItem { Id = 28, InvoiceId = 10, ItemName = "مياه", Quantity = 5, UnitPrice = 2m, LineTotal = 10m },
            new InvoiceItem { Id = 29, InvoiceId = 10, ItemName = "عصير", Quantity = 2, UnitPrice = 5m, LineTotal = 10m },
            new InvoiceItem { Id = 30, InvoiceId = 10, ItemName = "حليب", Quantity = 3, UnitPrice = 4m, LineTotal = 12m }
        );
    }
}
