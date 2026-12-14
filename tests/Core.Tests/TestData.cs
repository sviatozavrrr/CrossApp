using Core.Domain;

namespace Core.Tests;

internal static class TestData
{
    public static IReadOnlyList<Product> Items() =>
    [
        Product.Create(
            "1", "SKU-BIG", "Кабель", "м", 100),

        Product.Create(
            "2", "SKU-MID", "Цемент", "кг", 50),

        Product.Create(
            "3", "SKU-SMALL", "Розетка", "шт", 5),

        Product.Create(
            "4", "SKU-LOW", "Гвинт", "шт", -5)
    ];
}