using Core.Domain;
using Core.Reports;
using Xunit;

namespace Core.Tests;

public class ReportServiceTests
{
    [Theory] // запускається з різними вхідними даними.
    [InlineData(10, 2)]
    [InlineData(1, 0)]
    [InlineData(5, 1)]
    public void LowStock_CountsOnlyBelowThreshold( // тест перевіряє, що метод LowStock повертає лише товари, кількість яких нижча за заданий поріг
        int threshold, int expected)
    {
        var result = ReportService.LowStock(
            TestData.Items(), threshold);

        Assert.Equal(expected, result.Count);
    }

    [Fact]
    public void TopByQuantity_IsDeterministic() // тест перевіряє, що метод TopByQuantity повертає товари у порядку спадання кількості і є детермінованим
    {
        var result = ReportService.TopByQuantity(
            TestData.Items(), 2);

        Assert.Equal(
            new[] { "SKU-BIG", "SKU-MID" },
            result.Select(l => l.Sku));
    }

    [Fact]
    public void Totals_EmptyCollection_ReturnsZeros() // тест перевіряє, що метод Totals повертає нулі для порожньої колекції товарів
    {
        var result = ReportService.Totals(
            Array.Empty<Product>());

        Assert.Equal((0, 0, 0d, 0), result);
    }
}