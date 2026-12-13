using Core.Abstractions;
using Core.Domain;
using Core.Events;

namespace Core.Services;

public sealed class CatalogService(ICatalogStore store) // передача сервісу сховища через конструктор (dependency injection)
{
    private readonly ICatalogStore _store =
        store ?? throw new ArgumentNullException(nameof(store));

    // Подія зміни каталогу
    public event EventHandler<CatalogChangedEventArgs>? Changed; // оголошення події, яка сповіщає про зміни в каталозі

    // Виклик події
    private void OnChanged( // метод для виклику події зміни каталогу
        Product product, 
        CatalogChangeKind kind,
        int delta) 
    {
        Changed?.Invoke(
            this, // посилається на поточний екземпляр CatalogService
            new CatalogChangedEventArgs( 
                product.Id,
                kind,
                delta,
                product.Quantity
            )
        );
    }

    // Додавання нового товару
    public Product Add(
        string sku,
        string name,
        string unit,
        int quantity)
    {
        var product = Product.Create(
            Guid.NewGuid().ToString("N")[..8],
            sku,
            name,
            unit,
            quantity
        );

        _store.Add(product);

        OnChanged(product, CatalogChangeKind.Added, quantity); // виклик події після додавання нового товару

        return product;
    }

    // Надходження товару
    public void Receive(string id, int quantity)
    {
        var product = _store.GetById(id)
            ?? throw new DomainException(
                $"Немає запису з id={id}.");

        product.RegisterArrival(quantity);
        _store.Update(product);

        OnChanged(product, CatalogChangeKind.Received, quantity);
    }

    // Видача товару
    public void Issue(string id, int quantity)
    {
        var product = _store.GetById(id)
            ?? throw new DomainException(
                $"Немає запису з id={id}.");

        product.Issue(quantity);
        _store.Update(product);

        OnChanged(product, CatalogChangeKind.Issued, -quantity);
    }

    // Видалення товару
    public bool Remove(string id)
    {
        var product = _store.GetById(id);

        if (product is null)
            return false;

        bool removed = _store.Remove(id);

        if (removed)
            OnChanged(
                product,
                CatalogChangeKind.Removed,
                -product.Quantity
            );

        return removed;
    }

    // Отримання всіх товарів
    public IReadOnlyList<Product> All() => _store.List();

    // Пошук за ідентифікатором
    public Product? Find(string id) => _store.GetById(id);

    // Пошук за умовою через Func
    public IReadOnlyList<Product> FindAll( 
        Func<Product, bool> predicate)  
    {
        ArgumentNullException.ThrowIfNull(predicate);

        return _store.List()
            .Where(predicate)
            .ToList();
    }

    public async Task<int> ImportAsync(
        ICatalogImporter importer,
        string path,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(importer);

        ct.ThrowIfCancellationRequested();

        var items = await importer.LoadAsync(path, ct);

        int added = 0;

        foreach (var item in items)
        {
            ct.ThrowIfCancellationRequested();

            if (_store.GetById(item.Id) is not null)
                continue;

            _store.Add(item);

            OnChanged(
                item,
                CatalogChangeKind.Added,
                item.Quantity);

            added++;
        }

        return added;
    }

}