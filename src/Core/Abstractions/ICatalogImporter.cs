using Core.Domain;

namespace Core.Abstractions;

public interface ICatalogImporter
{
    Task<IReadOnlyList<Product>> LoadAsync( // інтерфейс, який визначає контракт для асинхронного імпорту товарів.
        string path,
        CancellationToken ct = default); // скасування імпорту
}