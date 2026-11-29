using System.Text;
using Core;
using Core.Abstractions;
using Core.Domain;
using Core.Dto;
using Core.Import;
using Core.Services;
using Core.Storage;

Console.OutputEncoding = Encoding.UTF8;

// Збережено можливість запуску CSV-імпортера з лабораторної №3.
if (args.Contains("--import", StringComparer.OrdinalIgnoreCase))
{
    int index = Array.FindIndex(args, a => a.Equals("--import", StringComparison.OrdinalIgnoreCase));
    string path = index + 1 < args.Length ? args[index + 1] : Path.Combine("data", "sample.csv");
    if (!File.Exists(path))
    {
        Console.WriteLine($"Файл не знайдено: {Path.GetFullPath(path)}");
        return 1;
    }
    ImportResult<ProductDto> result = ProductCsvImporter.Load(path);
    Console.WriteLine($"Завантажено записів: {result.Items.Count}");
    foreach (ProductDto p in result.Items.Take(5))
        Console.WriteLine($" {p.Id,-6} {p.Sku,-10} {p.Name,-26} {p.Quantity,5} {p.Unit}");
    foreach (string error in result.Errors)
        Console.WriteLine($" ! {error}");
    return 0;
}

// Composition root: тільки тут вибираємо конкретну реалізацію сховища.
bool useFile = args.Contains("--file", StringComparer.OrdinalIgnoreCase);
string dataPath = Path.Combine(AppContext.BaseDirectory, "data", "catalog.json");
ICatalogStore store = useFile
    ? new FileCatalogStore(dataPath)
    : new InMemoryCatalogStore(SampleData.Products());
CatalogService service = new(store);

try
{
    Console.WriteLine("=== Лабораторна №5: Склад ===");
    Console.WriteLine($"Сховище: {store.GetType().Name}");
    if (useFile)
        Console.WriteLine($"Файл: {dataPath}");
    Console.WriteLine($"Товарів до операцій: {service.All().Count}");

    Product created = service.Add("SKU-101", "Кабель UTP cat6", "м", 50);
    Console.WriteLine($"Додано: {created}");
    service.Receive(created.Id, 25);
    Console.WriteLine($"Після приходу 25: {service.Find(created.Id)}");
    service.Issue(created.Id, 10);
    Console.WriteLine($"Після видачі 10: {service.Find(created.Id)}");

    Console.WriteLine($"Товарів після операцій: {service.All().Count}");
    Console.WriteLine("Перші 5 товарів:");
    foreach (Product item in service.All().Take(5))
        Console.WriteLine($" {item}");

    Console.WriteLine("=== Перевірка відмов ===");
    TryDo("Неіснуючий id", () => service.Receive("NOT-FOUND", 5));
    TryDo("Дубль id", () => store.Add(Product.Create(created.Id, "SKU-DUP", "Дубль", "шт", 1)));
    TryDo("Видача понад залишок", () => service.Issue(created.Id, 1000));
    Console.WriteLine($"Залишок після відмов: {service.Find(created.Id)?.Quantity}");
    return 0;
}
catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Text.Json.JsonException or ArgumentException or InvalidOperationException)
{
    Console.Error.WriteLine($"Помилка: {ex.Message}");
    return 1;
}

static void TryDo(string label, Action action)
{
    try
    {
        action();
        Console.WriteLine($" {label}: ПОМИЛКА — очікуваного винятку не було");
    }
    catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
    {
        Console.WriteLine($" {label}: {ex.GetType().Name} — {ex.Message}");
    }
}
