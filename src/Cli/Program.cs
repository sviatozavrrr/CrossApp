using System.Text;
using Core;
using Core.Abstractions;
using Core.Domain;
using Core.Dto;
using Core.Events;
using Core.Import;
using Core.Services;
using Core.Storage;

Console.OutputEncoding = Encoding.UTF8;

// ==========================================
// ЛАБОРАТОРНА №3 — ІМПОРТ CSV
// ==========================================

if (args.Contains("--import", StringComparer.OrdinalIgnoreCase))
{
    int index = Array.FindIndex(args,
        a => a.Equals("--import", StringComparison.OrdinalIgnoreCase));

    string path = index + 1 < args.Length
        ? args[index + 1]
        : Path.Combine("data", "sample.csv");

    if (!File.Exists(path))
    {
        Console.WriteLine($"Файл не знайдено: {Path.GetFullPath(path)}");
        return 1;
    }

    ImportResult<ProductDto> result = ProductCsvImporter.Load(path);

    Console.WriteLine($"Завантажено записів: {result.Items.Count}");

    foreach (ProductDto p in result.Items.Take(5))
        Console.WriteLine(
            $" {p.Id,-6} {p.Sku,-10} {p.Name,-26} {p.Quantity,5} {p.Unit}");

    foreach (string error in result.Errors)
        Console.WriteLine($" ! {error}");

    return 0;
}

// ==========================================
// COMPOSITION ROOT — ВИБІР СХОВИЩА
// ==========================================

bool useFile = args.Contains("--file", StringComparer.OrdinalIgnoreCase);

string dataPath = Path.Combine(
    AppContext.BaseDirectory, "data", "catalog.json");

ICatalogStore store = useFile
    ? new FileCatalogStore(dataPath)
    : new InMemoryCatalogStore(SampleData.Products());

CatalogService service = new(store);

try
{
    // ==========================================
    // ЛАБОРАТОРНА №5
    // ==========================================

    Console.WriteLine("=== Лабораторна №5: Склад ===");
    Console.WriteLine($"Сховище: {store.GetType().Name}");

    if (useFile)
        Console.WriteLine($"Файл: {dataPath}");

    Console.WriteLine($"Товарів до операцій: {service.All().Count}");

    Product created = service.Add(
        "SKU-101", "Кабель UTP cat6", "м", 50);

    Console.WriteLine($"Додано: {created}");

    service.Receive(created.Id, 25);
    Console.WriteLine($"Після отримання 25: {service.Find(created.Id)}");

    service.Issue(created.Id, 10);
    Console.WriteLine($"Після видачі 10: {service.Find(created.Id)}");

    Console.WriteLine($"Товарів після операцій: {service.All().Count}");

    Console.WriteLine("Перші 5 товарів:");

    foreach (Product item in service.All().Take(5))
        Console.WriteLine($" {item}");

    Console.WriteLine("=== Перевірка відмов ===");

    TryDo("Неіснуючий id",
        () => service.Receive("NOT-FOUND", 5));

    TryDo("Дубль id",
        () => store.Add(Product.Create(
            created.Id, "SKU-DUP", "Дубль", "шт", 1)));

    TryDo("Видача понад залишок",
        () => service.Issue(created.Id, 1000));

    Console.WriteLine(
        $"Залишок після відмов: {service.Find(created.Id)?.Quantity}");

    // ==========================================
    // ЛАБОРАТОРНА №6
    // ==========================================

    Console.WriteLine();
    Console.WriteLine(new string('=', 65));
    Console.WriteLine("=== Лабораторна №6: Доменні події ===");
    Console.WriteLine(new string('=', 65));

    // Створення каталогу для журналу подій
    string logPath = Path.Combine(
        AppContext.BaseDirectory, "logs", "app.log");

    Directory.CreateDirectory(
        Path.GetDirectoryName(logPath)!);

    // Перший обробник: консоль та лог-файл
    void OnCatalogChanged(
        object? sender,
        CatalogChangedEventArgs e)
    {
        string line =
            $"{e.At:HH:mm:ss} {e.Kind,-8} {e.Id} " +
            $"{e.Delta,4:+0;-0;0} → залишок {e.QuantityAfter}";

        Console.WriteLine(line);

        try
        {
            File.AppendAllText(
                logPath, line + Environment.NewLine);
        }
        catch (Exception ex) when (
            ex is IOException or UnauthorizedAccessException)
        {
            Console.Error.WriteLine(
                $"Помилка запису журналу: {ex.Message}");
        }
    }

    // Підписка першого обробника
    service.Changed += OnCatalogChanged;

    // Другий обробник: лямбда із замиканням
    int changes = 0;

    EventHandler<CatalogChangedEventArgs> counter =
        (_, _) => changes++;

    service.Changed += counter;

    // 1. Успішні операції
    Console.WriteLine();
    Console.WriteLine("=== Успішні операції з подіями ===");

    Product eventProduct = service.Add(
        "SKU-102", "Кабель HDMI", "шт", 50);

    service.Receive(eventProduct.Id, 25);
    service.Issue(eventProduct.Id, 10);

    Console.WriteLine($"Подій отримано: {changes}");
    Console.WriteLine(
        $"Поточний залишок: {service.Find(eventProduct.Id)?.Quantity}");

    // 2. Перевірка помилкових операцій
    Console.WriteLine();
    Console.WriteLine("=== Перевірка відмов без подій ===");

    int beforeFailure = changes;

    TryDo("Від'ємна кількість",
        () => service.Receive(eventProduct.Id, -10));

    TryDo("Неіснуючий id",
        () => service.Receive("NOT-FOUND", 5));

    TryDo("Видача понад залишок",
        () => service.Issue(eventProduct.Id, 1000));

    Console.WriteLine($"Подій до відмов: {beforeFailure}");
    Console.WriteLine($"Подій після відмов: {changes}");

    // 3. Відписка першого обробника
    Console.WriteLine();
    Console.WriteLine("=== Відписка від логування ===");

    service.Changed -= OnCatalogChanged;

    Console.WriteLine("Перший обробник відписано.");
    Console.WriteLine("Виконуємо прихід ще 5 одиниць...");

    // Операція виконується без запису в журнал
    service.Receive(eventProduct.Id, 5);

    Console.WriteLine($"Подій отримано: {changes}");
    Console.WriteLine(
        $"Поточний залишок: {service.Find(eventProduct.Id)?.Quantity}");

    // 4. Пошук через Func
    Console.WriteLine();
    Console.WriteLine("=== Пошук через Func ===");

    // Створюємо товар із малим залишком для демонстрації
    Product lowStockProduct = service.Add(
        "SKU-103", "Перехідник USB", "шт", 5);

    Func<Product, bool> predicate = p => p.Quantity < 100;

    IReadOnlyList<Product> lowStock =
        service.FindAll(predicate);

    Console.WriteLine("Товари із залишком менше 10:");

    foreach (Product item in lowStock)
        Console.WriteLine($" {item}");

    Console.WriteLine($"Знайдено товарів: {lowStock.Count}");

    // 5. Відписка другого обробника
    service.Changed -= counter;

    Console.WriteLine();
    Console.WriteLine($"Усього подій отримано: {changes}");
    Console.WriteLine("Обидва обробники відписані.");
    Console.WriteLine($"Журнал подій: {logPath}");

    return 0;
}
catch (Exception ex) when (
    ex is IOException or
    UnauthorizedAccessException or
    System.Text.Json.JsonException or
    ArgumentException or
    InvalidOperationException)
{
    Console.Error.WriteLine($"Помилка: {ex.Message}");
    return 1;
}

// Допоміжний метод із делегатом Action
static void TryDo(string label, Action action)
{
    try
    {
        action();

        Console.WriteLine(
            $" {label}: ПОМИЛКА — очікуваного винятку не було");
    }
    catch (Exception ex) when (
        ex is ArgumentException or InvalidOperationException)
    {
        Console.WriteLine(
            $" {label}: {ex.GetType().Name} — {ex.Message}");
    }
}