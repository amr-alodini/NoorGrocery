using NoorGrocery.Api.Services;

namespace NoorGrocery.Tests;

public class InvoiceCalculatorTests
{
    [Fact]
    public void CalculateTotals_ShouldReturnCorrectAmounts()
    {
        // Arrange
        var items = new List<(int Quantity, decimal UnitPrice)>
        {
            (2, 15m),
            (1, 8m),
            (3, 5m)
        };

        // Act
        var result = InvoiceCalculator.CalculateTotals(items);

        // Assert
        Assert.Equal(53m, result.Subtotal);
        Assert.Equal(7.95m, result.TaxAmount);
        Assert.Equal(60.95m, result.Total);
    }
    [Fact]
    public void CalculateLineTotal_ShouldReturnCorrectAmount()
    {
        // Arrange
        int quantity = 3;
        decimal unitPrice = 15m;

        // Act
        var result = InvoiceCalculator.CalculateLineTotal(quantity, unitPrice);

        // Assert
        Assert.Equal(45m, result);
    }

    [Fact]
    public void CalculateLineTotal_ShouldThrowException_WhenQuantityIsZero()
    {
        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            InvoiceCalculator.CalculateLineTotal(0, 15m));
    }
    [Fact]
    public void CalculateLineTotal_ShouldThrowException_WhenUnitPriceIsZero()
    {
        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            InvoiceCalculator.CalculateLineTotal(3, 0m));
    }

}