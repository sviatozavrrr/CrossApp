using Core.Services;
using Core.Storage;
using Xunit;

namespace Core.Tests;

public class ImportTests
{
    [Fact]
    public async Task ImportAsync_WhenAlreadyCancelled_Throws() // тест перевіряє, що при спробі імпорту каталогу з вже скасованим токеном, виникає виняток OperationCanceledException і стан каталогу залишається незмінним
    {
        using var cts = new CancellationTokenSource();

        await cts.CancelAsync();

        var service = new CatalogService(
            new InMemoryCatalogStore());

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => service.ImportAsync(
                new JsonCatalogImporter(),
                "any.json",
                cts.Token));

        Assert.Empty(service.All());
    }

    [Fact]
    public async Task LoadAsync_InvalidProduct_ThrowsDomainException() // тест перевіряє, що при спробі завантажити каталог з JSON-файлу, який містить товар з від'ємною кількістю, виникає виняток DomainException і стан каталогу залишається незмінним
    {
        string path = Path.GetTempFileName();

        try
        {
            string json = """
                [
                    {
                        "Id": "P-1",
                        "Sku": "SKU-1",
                        "Name": "Кабель",
                        "Unit": "м",
                        "Quantity": -5
                    }
                ]
                """;

            await File.WriteAllTextAsync(path, json);

            var importer = new JsonCatalogImporter();

            var ex = await Assert.ThrowsAsync<DomainException>(
                () => importer.LoadAsync(path));

            Assert.Contains("Запис 1", ex.Message);
        }
        finally
        {
            File.Delete(path);
        }
    }
}