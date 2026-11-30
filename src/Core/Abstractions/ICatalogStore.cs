using Core.Domain;

namespace Core.Abstractions;

public interface ICatalogStore // інтерфейс для роботи з каталогом продуктів
{
    IReadOnlyList<Product> List();
    Product? GetById(string id);
    void Add(Product item);
    void Update(Product item);
    bool Remove(string id);
}
