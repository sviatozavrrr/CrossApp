using Core.Domain;
using Core.Dto;
using Core.Import;

Console.OutputEncoding = System.Text.Encoding.UTF8;

// Режим імпорту з лабораторної №3
if (args.Length > 0 && args[0] == "--import")
{
    string path = args.Length > 1
        ? args[1]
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

    if (result.Errors.Count > 0)
    {
        Console.WriteLine($"\nПропущено рядків: {result.Errors.Count}");

        foreach (string error in result.Errors)
            Console.WriteLine($" ! {error}");
    }

    return 0;
}

// Демонстрація лабораторної №4
Console.WriteLine("=== Сценарій 1: успішні операції ===");

Product product = Product.Create(
    "P-001", "sku-001", "Цемент М400 25кг", "шт", 100);

Console.WriteLine($"Початковий стан: {product}");

product.RegisterArrival(50);
Console.WriteLine($"Після надходження: {product}");

product.Issue(30);
Console.WriteLine($"Після видачі: {product}");

// Перевірка перетворення в DTO і назад
ProductDto dto = product.ToDto();
Product restored = Product.FromDto(dto);

Console.WriteLine($"Відновлений із DTO: {restored}");

Console.WriteLine();
Console.WriteLine("=== Сценарій 2: порушення інваріантів ===");

TryDo("Видача понад залишок", () => product.Issue(1000));

TryDo("Порожній SKU", () =>
    Product.Create("P-002", " ", "Пісок", "т", 10));

TryDo("Від'ємний залишок", () =>
    Product.Create("P-003", "SKU-003", "Цегла", "шт", -5));

TryDo("Нульове надходження", () =>
    product.RegisterArrival(0));

TryDo("Некоректний DTO", () =>
    Product.FromDto(new ProductDto(
        "P-004", "", "Фарба", "шт", 10)));

Console.WriteLine();
Console.WriteLine($"Кінцевий стан після помилок: {product}");

return 0;

static void TryDo(string title, Action action)
{
    try
    {
        action();
        Console.WriteLine(
            $" {title}: ПОМИЛКА — виняток не спрацював!");
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine(
            $" {title}: {ex.GetType().Name} — {ex.Message}");
    }
    catch (InvalidOperationException ex)
    {
        Console.WriteLine(
            $" {title}: {ex.GetType().Name} — {ex.Message}");
    }
}
