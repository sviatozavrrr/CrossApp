
using System.Text;
using System.Text.Json;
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

string command = args.FirstOrDefault(
    a => !a.StartsWith("--")) ?? "report-top";

bool isImport = command.Equals(
    "import-async", StringComparison.OrdinalIgnoreCase);

// Для імпорту використовуємо порожнє сховище,
// щоб початкові товари не дублювали імпортовані.
ICatalogStore store = useFile
    ? new FileCatalogStore(dataPath)
    : isImport
        ? new InMemoryCatalogStore()
        : new InMemoryCatalogStore(SampleData.Products());

CatalogService service = new(store);

if (args.Contains("import-json"))
{
    string importPath = Path.Combine("data", "supply.json");

    int index = Array.IndexOf(args, "import-json");

    if (index + 1 < args.Length &&
        !args[index + 1].StartsWith("--"))
    {
        importPath = args[index + 1];
    }

    using var importCts = new CancellationTokenSource();

    Console.CancelKeyPress += (_, e) =>
    {
        e.Cancel = true;
        importCts.Cancel();
    };

    if (args.Contains("--cancel"))
        importCts.Cancel();

    if (args.Contains("--timeout"))
        importCts.CancelAfter(TimeSpan.FromSeconds(2));

    service.Changed += (_, e) =>
    {
        Console.WriteLine(
            $"{e.Kind}: {e.Id}, залишок: {e.QuantityAfter}");
    };

    try
    {
        int added = await service.ImportAsync(
            new JsonCatalogImporter(),
            importPath,
            importCts.Token);

        Console.WriteLine($"Імпортовано записів: {added}");

        return 0;
    }
    catch (OperationCanceledException)
    {
        Console.WriteLine("Імпорт скасовано.");
        return 2;
    }
    catch (DomainException ex)
    {
        Console.WriteLine($"Дані відхилено: {ex.Message}");
        return 1;
    }
    catch (FileNotFoundException)
    {
        Console.WriteLine($"Файл не знайдено: {importPath}");
        return 1;
    }
    catch (System.Text.Json.JsonException ex)
    {
        Console.WriteLine($"Некоректний JSON: {ex.Message}");
        return 1;
    }
    catch (IOException ex)
    {
        Console.WriteLine($"Помилка файлу: {ex.Message}");
        return 1;
    }
    catch (UnauthorizedAccessException ex)
    {
        Console.WriteLine($"Помилка доступу: {ex.Message}");
        return 1;
    }
}

// Налаштування скасування операцій
using var cts = new CancellationTokenSource();

ConsoleCancelEventHandler cancelHandler = (_, e) =>
{
    e.Cancel = true;
    cts.Cancel();
};

Console.CancelKeyPress += cancelHandler;

try
{
    Console.WriteLine("=== CrossApp — Лабораторна №8 ===");
    Console.WriteLine($"Сховище: {store.GetType().Name}");
    Console.WriteLine();

    // Асинхронний імпорт
    if (isImport)
    {
        string importPath = Path.Combine(
            "data",
            args.Contains("--invalid")
                ? "invalid.json"
                : "sample.json");

        Console.WriteLine("=== Асинхронний імпорт JSON ===");
        Console.WriteLine($"Файл: {Path.GetFullPath(importPath)}");

        // Демонстрація скасування
        if (args.Contains("--cancel"))
            cts.Cancel();

        // Демонстрація тайм-ауту
        if (args.Contains("--timeout"))
            cts.CancelAfter(TimeSpan.FromSeconds(2));

        // Підписка на доменні події
        service.Changed += (_, e) =>
        {
            Console.WriteLine(
                $"Подія: {e.Kind} | " +
                $"ID: {e.Id} | " +
                $"Залишок: {e.QuantityAfter}");
        };

        int added = await service.ImportAsync(
            new JsonCatalogImporter(),
            importPath,
            cts.Token);

        Console.WriteLine();
        Console.WriteLine($"Імпортовано записів: {added}");
        Console.WriteLine(
            $"Загальна кількість товарів: {service.All().Count}");

        return 0;
    }

    // Звіти з лабораторної №7
    IReadOnlyList<Product> items = service.All();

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
                ReportService.LowStock(items, 50));
            break;

        case "report-groups":
            Console.WriteLine(
                "=== Групування за одиницями вимірювання ===");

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

            Console.WriteLine(
                $"Кількість позицій: {totals.Items}");

            Console.WriteLine(
                $"Загальний залишок: {totals.Total}");

            Console.WriteLine(
                $"Середній залишок: {totals.Average:F2}");

            Console.WriteLine(
                $"Максимальний залишок: {totals.Max}");
            break;

        case "report-deferred":
            Console.WriteLine(
                "=== Відкладене виконання LINQ ===");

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
            Console.WriteLine("  import-async");
            Console.WriteLine("  import-async --cancel");
            Console.WriteLine("  import-async --timeout");
            Console.WriteLine("  import-async --invalid");
            return 1;
    }

    return 0;
}
catch (OperationCanceledException)
{
    Console.WriteLine("Імпорт скасовано.");
    return 2;
}
catch (DomainException ex)
{
    Console.Error.WriteLine($"Дані відхилено: {ex.Message}");
    return 1;
}
catch (FileNotFoundException ex)
{
    Console.Error.WriteLine(
        $"Файл не знайдено: {ex.FileName}");
    return 1;
}
catch (JsonException ex)
{
    Console.Error.WriteLine(
        $"Некоректний формат JSON: {ex.Message}");
    return 1;
}
catch (Exception ex) when (
    ex is IOException or
    UnauthorizedAccessException or
    System.Text.Json.JsonException or
    ArgumentException or
    InvalidOperationException or
    DomainException or
    OverflowException)
{
    Console.Error.WriteLine($"Помилка: {ex.Message}");
    return 1;
}
finally
{
    Console.CancelKeyPress -= cancelHandler;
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
