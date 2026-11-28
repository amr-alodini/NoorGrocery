namespace NoorGrocery.Api.Services;

public static class InvoiceCalculator
{
    public const decimal TaxRate = 0.15m;

    public static decimal CalculateLineTotal(int quantity, decimal unitPrice)
    {
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity));
        if (unitPrice <= 0) throw new ArgumentOutOfRangeException(nameof(unitPrice));
        return decimal.Round(quantity * unitPrice, 2);
    }

    public static (decimal Subtotal, decimal TaxAmount, decimal Total) CalculateTotals(IEnumerable<(int Quantity, decimal UnitPrice)> items)
    {
        var subtotal = decimal.Round(items.Sum(x => CalculateLineTotal(x.Quantity, x.UnitPrice)), 2);
        var tax = decimal.Round(subtotal * TaxRate, 2);
        return (subtotal, tax, decimal.Round(subtotal + tax, 2));
    }
}
