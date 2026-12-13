using Core.Domain;

namespace Core.Reports;

public static class ReportService
{
    // 1. Товари з малим залишком
    public static IReadOnlyList<StockLine> LowStock( 
        IEnumerable<Product> source, // інтерфейс, який дозволяє послідовно перебирати елементи колекції.
        int threshold) =>
        source
            .Where(p => p.Quantity < threshold)
            .OrderBy(p => p.Quantity)
            .ThenBy(p => p.Sku, StringComparer.Ordinal)
            .Select(p => new StockLine(
                p.Sku, p.Name, p.Quantity, p.Unit))
            .ToList();

    // 2. Топ-N товарів за кількістю
    public static IReadOnlyList<StockLine> TopByQuantity(
        IEnumerable<Product> source,
        int n) =>
        source
            .OrderByDescending(p => p.Quantity)
            .ThenBy(p => p.Sku, StringComparer.Ordinal)
            .Take(n)
            .Select(p => new StockLine(
                p.Sku, p.Name, p.Quantity, p.Unit))
            .ToList();

    // 3. Групування за одиницею вимірювання
    public static IReadOnlyList<GroupSummary> ByUnit( 
        IEnumerable<Product> source) =>
        source
            .GroupBy(p => p.Unit,
                StringComparer.OrdinalIgnoreCase)
            .Select(g => new GroupSummary(
                g.Key,
                g.Count(),
                g.Sum(p => p.Quantity)))
            .OrderByDescending(g => g.TotalQuantity)
            .ThenBy(g => g.Key, StringComparer.Ordinal)
            .ToList();

    // 4. Загальні статистичні показники
    public static (
        int Items, // кількість товарів
        int Total, // сума залишків
        double Average,
        int Max) Totals(
            IEnumerable<Product> source)
    {
        var list = source.ToList();

        if (list.Count == 0)
            return (0, 0, 0d, 0);

        return (
            list.Count,
            list.Sum(p => p.Quantity),
            list.Average(p => p.Quantity),
            list.Max(p => p.Quantity)
        );

    }
    
    // 5. Демонстрація відкладеного виконання LINQ
    public static (
        int Before,
        int After,
        int Snapshot,
        int AfterClear) DeferredDemo(
            IEnumerable<Product> items)
    {
        var source = items.ToList(); // окремий список

        // Побудова запиту без його виконання
        var query = source.Where(p => p.Quantity < 10);

        // Перше виконання запиту
        int before = query.Count();

        // Зміна джерела даних
        source.Add(Product.Create(
            "TMP-001", "SKU-999", "Скоба", "шт", 3));

        // Повторне виконання запиту
        int after = query.Count();

        // Матеріалізація результату
        var snapshot = query.ToList();

        // Очищення початкового списку
        source.Clear();

        return (
            before,
            after,
            snapshot.Count,
            query.Count()
        );
    }

}