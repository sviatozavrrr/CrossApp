
using System.Text;
using Core;
using Core.Abstractions;
using Core.Domain;
using Core.Reports;
using Core.Services;
using Core.Storage;

Console.OutputEncoding = Encoding.UTF8;

// Вибір сховища
bool useFile = args.Contains(
    "--file", StringComparer.OrdinalIgnoreCase);

string dataPath = Path.Combine(
    AppContext.BaseDirectory, "data", "catalog.json");

ICatalogStore store = useFile
    ? new FileCatalogStore(dataPath)
    : new InMemoryCatalogStore(SampleData.Products());

CatalogService service = new(store);

try
{
    IReadOnlyList<Product> items = service.All();

    string command = args.FirstOrDefault(
        a => !a.StartsWith("--")) ?? "report-top";

    Console.WriteLine("=== CrossApp — Лабораторна №7 ===");
    Console.WriteLine($"Сховище: {store.GetType().Name}");
    Console.WriteLine($"Кількість товарів: {items.Count}");
    Console.WriteLine();

    switch (command.ToLowerInvariant())
    {
        case "report-top":
            Console.WriteLine("=== ТОП-5 товарів за залишком ===");

            PrintReport(
                ReportService.TopByQuantity(items, 5));
            break;

        case "report-low":
            Console.WriteLine("=== Дефіцитні товари ===");

            PrintReport(
                ReportService.LowStock(items, 10));
            break;

        case "report-groups":
            Console.WriteLine("=== Групування за одиницями вимірювання ===");

            Console.WriteLine(
                $" {"Одиниця",-12} {"Позицій",10} {"Залишок",12}");

            Console.WriteLine(new string('-', 40));

            foreach (var group in ReportService.ByUnit(items))
            {
                Console.WriteLine(
                    $" {group.Key,-12} " +
                    $"{group.Count,10} " +
                    $"{group.TotalQuantity,12}");
            }
            break;

        case "report-sum":
            Console.WriteLine("=== Загальна статистика ===");

            var totals = ReportService.Totals(items);

            Console.WriteLine($"Кількість позицій: {totals.Items}");
            Console.WriteLine($"Загальний залишок: {totals.Total}");
            Console.WriteLine($"Середній залишок:  {totals.Average:F2}");
            Console.WriteLine($"Максимальний залишок: {totals.Max}");
            break;

        case "report-deferred":
            Console.WriteLine("=== Відкладене виконання LINQ ===");

            var demo = ReportService.DeferredDemo(items);

            Console.WriteLine(
                $"Дефіцитних до зміни: {demo.Before}");

            Console.WriteLine(
                $"Дефіцитних після зміни: {demo.After}");

            Console.WriteLine(
                $"У знімку після очищення джерела: {demo.Snapshot}");

            Console.WriteLine(
                $"У запиті після очищення джерела: {demo.AfterClear}");
            break;

        default:
            Console.WriteLine("Невідома команда.");
            Console.WriteLine("Доступні команди:");
            Console.WriteLine("  report-top");
            Console.WriteLine("  report-low");
            Console.WriteLine("  report-groups");
            Console.WriteLine("  report-sum");
            Console.WriteLine("  report-deferred");
            return 1;
    }

    return 0;
}
catch (Exception ex) when (
    ex is IOException or
    UnauthorizedAccessException or
    System.Text.Json.JsonException or
    ArgumentException or
    InvalidOperationException or
    OverflowException)
{
    Console.Error.WriteLine($"Помилка: {ex.Message}");
    return 1;
}

// Форматований вивід звіту
static void PrintReport(IReadOnlyList<StockLine> lines)
{
    Console.WriteLine(
        $" {"SKU",-12} {"Назва",-28} {"Залишок",8} {"Од."}");

    Console.WriteLine(new string('-', 60));

    foreach (StockLine line in lines)
    {
        Console.WriteLine(
            $" {line.Sku,-12} " +
            $"{line.Name,-28} " +
            $"{line.Quantity,8} {line.Unit}");
    }

    if (lines.Count == 0)
        Console.WriteLine("Записів не знайдено.");
}
