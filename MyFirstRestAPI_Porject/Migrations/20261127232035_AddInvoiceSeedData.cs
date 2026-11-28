using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NoorGrocery.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddInvoiceSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
          

            migrationBuilder.InsertData(
                table: "Invoices",
                columns: new[] { "Id", "CreatedAtUtc", "CustomerName", "IdempotencyKey", "RequestHash", "Subtotal", "TaxAmount", "TaxRate", "Total" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "أحمد محمد", "seed-invoice-001", "seed-hash-001", 53m, 2.65m, 0.05m, 55.65m },
                    { 2, new DateTime(2026, 11, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "محمد علي", "seed-invoice-002", "seed-hash-002", 32m, 1.60m, 0.05m, 33.60m },
                    { 3, new DateTime(2026, 11, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "خالد حسن", "seed-invoice-003", "seed-hash-003", 42m, 2.10m, 0.05m, 44.10m },
                    { 4, new DateTime(2026, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "عبدالله صالح", "seed-invoice-004", "seed-hash-004", 73m, 3.65m, 0.05m, 76.65m },
                    { 5, new DateTime(2026, 11, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "سامي أحمد", "seed-invoice-005", "seed-hash-005", 39m, 1.95m, 0.05m, 40.95m },
                    { 6, new DateTime(2026, 11, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "ياسر علي", "seed-invoice-006", "seed-hash-006", 36m, 1.80m, 0.05m, 37.80m },
                    { 7, new DateTime(2026, 11, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "فهد محمد", "seed-invoice-007", "seed-hash-007", 39m, 1.95m, 0.05m, 40.95m },
                    { 8, new DateTime(2026, 11, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "إبراهيم حسن", "seed-invoice-008", "seed-hash-008", 61m, 3.05m, 0.05m, 64.05m },
                    { 9, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "مازن عبدالله", "seed-invoice-009", "seed-hash-009", 26m, 1.30m, 0.05m, 27.30m },
                    { 10, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "عمار صالح", "seed-invoice-010", "seed-hash-010", 32m, 1.60m, 0.05m, 33.60m }
                });

            migrationBuilder.InsertData(
                table: "InvoiceItems",
                columns: new[] { "Id", "InvoiceId", "ItemName", "LineTotal", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 1, 1, "أرز", 30m, 2, 15m },
                    { 2, 1, "زيت", 8m, 1, 8m },
                    { 3, 1, "سكر", 15m, 3, 5m },
                    { 4, 2, "حليب", 8m, 2, 4m },
                    { 5, 2, "خبز", 10m, 5, 2m },
                    { 6, 2, "جبن", 14m, 1, 14m },
                    { 7, 3, "دقيق", 20m, 2, 10m },
                    { 8, 3, "سكر", 10m, 2, 5m },
                    { 9, 3, "شاي", 12m, 1, 12m },
                    { 10, 4, "أرز", 45m, 3, 15m },
                    { 11, 4, "دجاج", 20m, 1, 20m },
                    { 12, 4, "زيت", 8m, 1, 8m },
                    { 13, 5, "عصير", 15m, 3, 5m },
                    { 14, 5, "بسكويت", 12m, 2, 6m },
                    { 15, 5, "حليب", 12m, 3, 4m },
                    { 16, 6, "بيض", 16m, 2, 8m },
                    { 17, 6, "جبن", 12m, 1, 12m },
                    { 18, 6, "خبز", 8m, 4, 2m },
                    { 19, 7, "شاي", 14m, 2, 7m },
                    { 20, 7, "قهوة", 15m, 1, 15m },
                    { 21, 7, "سكر", 10m, 2, 5m },
                    { 22, 8, "دقيق", 30m, 3, 10m },
                    { 23, 8, "زيت", 16m, 2, 8m },
                    { 24, 8, "أرز", 15m, 1, 15m },
                    { 25, 9, "تفاح", 12m, 3, 4m },
                    { 26, 9, "موز", 6m, 2, 3m },
                    { 27, 9, "برتقال", 8m, 4, 2m },
                    { 28, 10, "مياه", 10m, 5, 2m },
                    { 29, 10, "عصير", 10m, 2, 5m },
                    { 30, 10, "حليب", 12m, 3, 4m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "InvoiceItems",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "InvoiceItems",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "InvoiceItems",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "InvoiceItems",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "InvoiceItems",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "InvoiceItems",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "InvoiceItems",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "InvoiceItems",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "InvoiceItems",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "InvoiceItems",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "InvoiceItems",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "InvoiceItems",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "InvoiceItems",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "InvoiceItems",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "InvoiceItems",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "InvoiceItems",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "InvoiceItems",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "InvoiceItems",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "InvoiceItems",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "InvoiceItems",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "InvoiceItems",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "InvoiceItems",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "InvoiceItems",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "InvoiceItems",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "InvoiceItems",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "InvoiceItems",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "InvoiceItems",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "InvoiceItems",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "InvoiceItems",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "InvoiceItems",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Invoices",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Invoices",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Invoices",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Invoices",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Invoices",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Invoices",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Invoices",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Invoices",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Invoices",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Invoices",
                keyColumn: "Id",
                keyValue: 10);

        }
    }
}
